#!/usr/bin/env python3
"""Valida o catálogo YAML do TechKit (schema e regras editoriais).

Regras verificadas:
- cada arquivo de categoria tem `id`, `name` e `items` não vazio;
- itens têm `id` (slug), `name`, `homepage` https;
- IDs de itens únicos em todo o catálogo;
- IDs winget sem sufixo de versão final numérico (ex.: `.16`, `.7`, `.3`, `.8.2`);
- sem hosts proibidos (TeraBox, bios-pw.org) e sem ativadores;
- `_retired.yaml`: campos obrigatórios, `replaced_by` aponta para itens existentes;
- kits: IDs existem no catálogo e sem repetição;
- opcionalmente (`--check-packages`) consulta a API do Chocolatey para confirmar os pacotes choco.

Requer PyYAML (`pip install pyyaml`).
"""

from __future__ import annotations

import argparse
import re
import sys
import urllib.parse
import urllib.request
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
CATALOG_DIR = ROOT / "catalog"
KITS_DIR = CATALOG_DIR / "kits"

SLUG_RE = re.compile(r"^[a-z0-9]+(?:-[a-z0-9]+)*$")
ID_RE = re.compile(r"^[A-Za-z0-9][A-Za-z0-9._+\-]+$")
DENY_FRAGMENTS = ("terabox", "massgrave", "bios-pw", "activation-scripts")
VERSIONED_WINGET_RE = re.compile(r"\.[0-9]+(?:\.[0-9]+)?$")
ALLOWED_VERSIONED = {
    "Microsoft.DotNet.DesktopRuntime.10",
    "EclipseAdoptium.Temurin.25.JRE",
    "Microsoft.VCRedist.2015+.x64",
    "Microsoft.VCRedist.2015+.x86",
    # IDs de linha principal de produto (não são versão fixa de patch)
    "SublimeHQ.SublimeText.4",
    "PrimateLabs.Geekbench.6",
}


def is_https(url: str) -> bool:
    parsed = urllib.parse.urlparse(url)
    return parsed.scheme == "https" and bool(parsed.netloc)


def check_choco(pkg: str) -> bool:
    url = (
        "https://community.chocolatey.org/api/v2/FindPackagesById()"
        f"?id=%27{pkg}%27&$orderby=Version%20desc&$top=1"
    )
    req = urllib.request.Request(url, headers={"User-Agent": "TechKit-Validator/1.0"})
    try:
        with urllib.request.urlopen(req, timeout=20) as resp:
            body = resp.read().decode("utf-8", "replace")
        return "<entry>" in body or "<entry " in body
    except Exception:  # noqa: BLE001
        return False


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check-packages", action="store_true")
    args = parser.parse_args()

    errors: list[str] = []
    warnings: list[str] = []
    items: dict[str, dict] = {}
    winget_ids: dict[str, str] = {}
    choco_ids: dict[str, str] = {}

    cat_files = [p for p in sorted(CATALOG_DIR.glob("*.yaml")) if not p.name.startswith("_")]
    if not cat_files:
        errors.append("Nenhum arquivo de categoria encontrado em catalog/")
    for path in cat_files:
        data = yaml.safe_load(path.read_text(encoding="utf-8"))
        if not isinstance(data, dict):
            errors.append(f"{path.name}: raiz deve ser um mapa")
            continue
        for field in ("id", "name", "items"):
            if field not in data:
                errors.append(f"{path.name}: campo obrigatório ausente: {field}")
        if data.get("id") and path.stem != data["id"]:
            errors.append(f"{path.name}: id '{data['id']}' não corresponde ao nome do arquivo")
        listed = data.get("items") or []
        if not listed:
            errors.append(f"{path.name}: categoria sem itens")
        for item in listed:
            where = f"{path.name}:{item.get('id', '?')}"
            for field in ("id", "name", "homepage"):
                if not item.get(field):
                    errors.append(f"{where}: campo obrigatório ausente: {field}")
            item_id = item.get("id", "")
            if item_id and not SLUG_RE.match(item_id):
                errors.append(f"{where}: id fora do padrão slug ({item_id!r})")
            if item_id in items:
                errors.append(f"{where}: id duplicado")
            items[item_id] = {**item, "_category": data.get("id")}
            homepage = item.get("homepage", "")
            if homepage and not is_https(homepage):
                errors.append(f"{where}: homepage deve ser https ({homepage})")
            if item.get("download") and not is_https(item["download"]):
                errors.append(f"{where}: download deve ser https")
            if item.get("sha256") and not re.match(r"^[a-f0-9]{64}$", item["sha256"]):
                errors.append(f"{where}: sha256 inválido")
            for url in (homepage, item.get("download", "")):
                low = url.lower()
                if any(frag in low for frag in DENY_FRAGMENTS):
                    errors.append(f"{where}: URL em host/fragmento proibido: {url}")
            winget = item.get("winget")
            if winget:
                if not ID_RE.match(winget) or " " in winget:
                    errors.append(f"{where}: winget inválido ({winget!r})")
                if winget in winget_ids:
                    errors.append(f"{where}: winget duplicado com {winget_ids[winget]} ({winget})")
                winget_ids[winget] = where
                if VERSIONED_WINGET_RE.search(winget) and winget not in ALLOWED_VERSIONED:
                    errors.append(f"{where}: winget com versão fixa ({winget}); use o ID sem versão")
            choco = item.get("choco")
            if choco:
                if not re.match(r"^[a-z0-9][a-z0-9.\-]+$", choco):
                    errors.append(f"{where}: choco inválido ({choco!r})")
                if choco in choco_ids:
                    errors.append(f"{where}: choco duplicado com {choco_ids[choco]} ({choco})")
                choco_ids[choco] = where
            if not winget and not choco and not item.get("download") and not homepage:
                errors.append(f"{where}: sem forma de instalação/download")

    # _retired.yaml
    retired_path = CATALOG_DIR / "_retired.yaml"
    if not retired_path.exists():
        errors.append("catalog/_retired.yaml ausente")
    else:
        retired_data = yaml.safe_load(retired_path.read_text(encoding="utf-8")) or {}
        seen_retired: set[str] = set()
        for entry in retired_data.get("retired", []):
            where = f"_retired.yaml:{entry.get('id', '?')}"
            for field in ("id", "name", "since", "reason", "replaced_by"):
                if field not in entry:
                    errors.append(f"{where}: campo obrigatório ausente: {field}")
            rid = entry.get("id", "")
            if rid in seen_retired:
                errors.append(f"{where}: id duplicado")
            seen_retired.add(rid)
            if rid in items:
                errors.append(f"{where}: item aposentado ainda está ativo no catálogo")
            if not isinstance(entry.get("replaced_by"), list):
                errors.append(f"{where}: replaced_by deve ser uma lista")
            for repl in entry.get("replaced_by", []):
                if repl not in items:
                    errors.append(f"{where}: replaced_by aponta para item inexistente: {repl}")
            if not re.match(r"^\d{4}(-\d{2}-\d{2})?$", str(entry.get("since", ""))):
                errors.append(f"{where}: since deve ser YYYY ou YYYY-MM-DD")

    # kits
    kit_files = sorted(KITS_DIR.glob("*.yaml"))
    if not kit_files:
        errors.append("Nenhum kit encontrado em catalog/kits/")
    for path in kit_files:
        data = yaml.safe_load(path.read_text(encoding="utf-8")) or {}
        if data.get("id") != path.stem:
            errors.append(f"kits/{path.name}: id deve ser '{path.stem}'")
        listed = data.get("items") or []
        if not listed:
            errors.append(f"kits/{path.name}: kit sem itens")
        if len(listed) != len(set(listed)):
            errors.append(f"kits/{path.name}: itens duplicados")
        for ref in listed:
            if ref not in items:
                errors.append(f"kits/{path.name}: item inexistente: {ref}")

    # checagem opcional de pacotes choco
    if args.check_packages and choco_ids:
        print(f"Consultando API do Chocolatey para {len(choco_ids)} pacotes...")
        for pkg in sorted(choco_ids):
            if not check_choco(pkg):
                errors.append(f"Chocolatey: pacote não encontrado: {pkg} ({choco_ids[pkg]})")

    print(f"Itens ativos: {len(items)} · winget: {len(winget_ids)} · choco: {len(choco_ids)}")
    for warning in warnings:
        print(f"[aviso] {warning}")
    if errors:
        print(f"\n{len(errors)} erro(s) encontrado(s):", file=sys.stderr)
        for err in errors:
            print(f"  - {err}", file=sys.stderr)
        return 1
    print("Catálogo válido. ✅")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
