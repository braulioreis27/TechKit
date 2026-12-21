#!/usr/bin/env python3
"""Verifica todos os links oficiais do catálogo TechKit.

Lê `catalog/*.yaml` (ignorando arquivos iniciados por `_`) e testa cada
`homepage` e `download` com requisições HTTP reais:

- `ok`:       HTTP 2xx sem redirecionamento de outro host/path
- `redirect`: HTTP 2xx após redirecionamento (a URL final é registrada)
- `manual`:   HTTP 401/403/406/429/503 ou bloqueio anti-bot (não é link quebrado)
- `broken`:   HTTP 404/410 ou falha de DNS (o CI falha com `--fail-on-broken`)

Saídas:
- `catalog/link-status.json`
- `docs/LINK-REPORT.md`

Requer PyYAML (`pip install pyyaml`). Uso:

    python3 tools/linkcheck.py [--fail-on-broken] [--workers 12] [--timeout 20]
"""

from __future__ import annotations

import argparse
import concurrent.futures
import datetime as dt
import json
import socket
import ssl
import sys
import urllib.error
import urllib.parse
import urllib.request
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[1]
CATALOG_DIR = ROOT / "catalog"
DOCS_DIR = ROOT / "docs"

USER_AGENT = (
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 "
    "(KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36 TechKit-LinkCheck/1.0"
)

MANUAL_CODES = {401, 403, 406, 429, 503, 999}


class _NoRedirect(urllib.request.HTTPRedirectHandler):
    """Captura o redirecionamento para registrarmos a URL final."""

    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None


def _request(url: str, timeout: int, method: str = "GET") -> tuple[int | None, str | None, str | None]:
    """Retorna (status, final_url, error). Não segue redirects automaticamente."""
    req = urllib.request.Request(url, method=method)
    req.add_header("User-Agent", USER_AGENT)
    req.add_header("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8")
    req.add_header("Accept-Language", "pt-BR,pt;q=0.9,en;q=0.8")
    opener = urllib.request.build_opener(_NoRedirect)
    try:
        with opener.open(req, timeout=timeout) as resp:
            resp.read(2048)
            return resp.status, resp.geturl(), None
    except urllib.error.HTTPError as exc:
        location = exc.headers.get("Location") if exc.headers else None
        if exc.code in (301, 302, 303, 307, 308) and location:
            return exc.code, urllib.parse.urljoin(url, location), None
        return exc.code, url, None
    except urllib.error.URLError as exc:
        reason = exc.reason
        if isinstance(reason, socket.gaierror):
            return None, url, f"DNS: {reason}"
        if isinstance(reason, ssl.SSLError):
            return None, url, f"TLS: {reason}"
        return None, url, f"URL: {reason}"
    except socket.timeout:
        return None, url, "timeout"
    except Exception as exc:  # noqa: BLE001 - relatório precisa registrar qualquer falha
        return None, url, f"{type(exc).__name__}: {exc}"


def check_url(url: str, timeout: int) -> dict:
    """Faz HEAD e, se necessário, GET seguindo até 6 redirecionamentos."""
    current = url
    redirects: list[str] = []
    for _ in range(6):
        status, final_url, error = _request(current, timeout, method="HEAD")
        if error or status in (400, 403, 405, 406, 429, 500, 501, 503, 999) or status is None:
            # Muitos servidores recusam HEAD; tenta GET antes de classificar.
            status, final_url, error = _request(current, timeout, method="GET")
        if error:
            return {
                "url": url,
                "status": "broken" if error.startswith("DNS") else "manual",
                "http_code": None,
                "final_url": None,
                "detail": error,
            }
        if status in (301, 302, 303, 307, 308) and final_url and final_url != current:
            redirects.append(final_url)
            current = final_url
            continue
        break

    if status is None:
        return {"url": url, "status": "manual", "http_code": None, "final_url": current, "detail": "sem resposta"}
    if 200 <= status < 300:
        if current != url:
            return {
                "url": url,
                "status": "redirect",
                "http_code": status,
                "final_url": current,
                "detail": "redirecionado; atualizar URL do catálogo",
            }
        return {"url": url, "status": "ok", "http_code": status, "final_url": current, "detail": ""}
    if status in MANUAL_CODES:
        return {
            "url": url,
            "status": "manual",
            "http_code": status,
            "final_url": current,
            "detail": "bloqueio anti-bot ou acesso manual necessário",
        }
    if status in (404, 410):
        return {
            "url": url,
            "status": "broken",
            "http_code": status,
            "final_url": current,
            "detail": "não encontrado",
        }
    return {
        "url": url,
        "status": "manual",
        "http_code": status,
        "final_url": current,
        "detail": f"HTTP {status}",
    }


def load_targets() -> list[dict]:
    targets: list[dict] = []
    for path in sorted(CATALOG_DIR.glob("*.yaml")):
        if path.name.startswith("_"):
            continue
        data = yaml.safe_load(path.read_text(encoding="utf-8"))
        for item in data.get("items", []):
            targets.append(
                {
                    "key": item["id"],
                    "item_id": item["id"],
                    "name": item["name"],
                    "category": data["id"],
                    "field": "homepage",
                    "url": item["homepage"],
                }
            )
            if item.get("download"):
                targets.append(
                    {
                        "key": f"{item['id']}#download",
                        "item_id": item["id"],
                        "name": item["name"],
                        "category": data["id"],
                        "field": "download",
                        "url": item["download"],
                    }
                )
    return targets


def write_reports(results: list[dict], targets: list[dict]) -> None:
    checked_at = dt.datetime.now(dt.timezone.utc).replace(microsecond=0).isoformat()
    by_key = {r["key"]: r for r in results}
    status_doc = {
        "checked_at": checked_at,
        "summary": {},
        "links": {
            key: {k: v for k, v in res.items() if k not in ("key", "name", "item_id", "category", "field")}
            for key, res in sorted(by_key.items())
        },
    }
    counts: dict[str, int] = {}
    for r in results:
        counts[r["status"]] = counts.get(r["status"], 0) + 1
    status_doc["summary"] = counts
    (CATALOG_DIR / "link-status.json").write_text(
        json.dumps(status_doc, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    names = {t["key"]: t for t in targets}
    out: list[str] = []
    out.append("<!-- Documento gerado por tools/linkcheck.py. Não edite manualmente. -->")
    out.append("# Relatório de links do catálogo")
    out.append("")
    out.append(f"Última verificação: **{checked_at}**")
    out.append("")
    out.append("| Status | Quantidade |")
    out.append("|--------|------------|")
    for st in ("ok", "redirect", "manual", "broken"):
        out.append(f"| {st} | {counts.get(st, 0)} |")
    out.append("")
    out.append(f"Total de URLs verificadas: **{len(results)}**")
    out.append("")
    out.append("Legenda: `ok` = 2xx; `redirect` = 2xx após redirecionar (atualizar URL);")
    out.append("`manual` = 401/403/429/503 ou bloqueio anti-bot (revisar periodicamente);")
    out.append("`broken` = 404/410 ou falha de DNS (precisa de correção).")
    out.append("")

    def section(title: str, status: str) -> None:
        rows = [r for r in results if r["status"] == status]
        out.append(f"## {title} ({len(rows)})")
        out.append("")
        if not rows:
            out.append("Nenhum. ✅" if status == "ok" else "Nenhum.")
            out.append("")
            return
        out.append("| Item | Campo | URL | HTTP | Detalhe |")
        out.append("|------|-------|-----|------|---------|")
        for r in sorted(rows, key=lambda x: (x["name"].lower(), x["field"])):
            detail = r["detail"] or ""
            if r.get("final_url") and r["status"] == "redirect":
                detail = f"→ {r['final_url']}"
            out.append(
                f"| {r['name']} | {r['field']} | {r['url']} | {r['http_code'] or '—'} | {detail} |"
            )
        out.append("")

    section("Links quebrados", "broken")
    section("Redirecionamentos", "redirect")
    section("Verificação manual / anti-bot", "manual")
    out.append("## Detalhamento completo")
    out.append("")
    out.append("| Item | Campo | URL | Status | HTTP |")
    out.append("|------|-------|-----|--------|------|")
    for t in sorted(targets, key=lambda x: (x["name"].lower(), x["field"])):
        r = by_key[t["key"]]
        out.append(f"| {names[t['key']]['name']} | {t['field']} | {t['url']} | {r['status']} | {r['http_code'] or '—'} |")
    out.append("")
    (DOCS_DIR / "LINK-REPORT.md").write_text("\n".join(out) + "\n", encoding="utf-8")


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--fail-on-broken", action="store_true")
    parser.add_argument("--workers", type=int, default=12)
    parser.add_argument("--timeout", type=int, default=20)
    args = parser.parse_args()

    targets = load_targets()
    print(f"Verificando {len(targets)} URLs com {args.workers} threads...")
    results: list[dict] = []
    with concurrent.futures.ThreadPoolExecutor(max_workers=args.workers) as pool:
        futures = {
            pool.submit(check_url, t["url"], args.timeout): t for t in targets
        }
        for fut in concurrent.futures.as_completed(futures):
            t = futures[fut]
            res = fut.result()
            res.update({k: t[k] for k in ("key", "item_id", "name", "category", "field")})
            results.append(res)
            icon = {"ok": "OK ", "redirect": "RED", "manual": "MAN", "broken": "ERR"}[res["status"]]
            if res["status"] != "ok":
                print(f"[{icon}] {t['name']} ({t['field']}): {t['url']} -> {res['http_code']} {res['detail']}")
    write_reports(results, targets)
    counts: dict[str, int] = {}
    for r in results:
        counts[r["status"]] = counts.get(r["status"], 0) + 1
    print("Resumo:", counts)
    print("Relatórios gravados em docs/LINK-REPORT.md e catalog/link-status.json")
    if args.fail_on_broken and counts.get("broken", 0) > 0:
        print(f"Falha: {counts['broken']} link(s) quebrado(s).", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
