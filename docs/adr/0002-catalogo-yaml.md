# ADR 0002 - Catálogo em YAML como fonte única

- **Status**: aceita
- **Data**: 2026-12-21

## Contexto

Nos repositórios legados, a lista de softwares existia duplicada em
`Menu_Principal.md` (documentação) e em `my_softwares_dev.py` (código), com
links quebrados, IDs conflitantes, kits duplicados e itens pagos via TeraBox.
Era difícil revisar mudanças e testar o catálogo.

## Decisão

- O catálogo ativo fica em `catalog/<categoria>.yaml`; cada arquivo declara
  `id`, `name` e `items`.
- Itens têm `id` slug, `name`, `homepage` (https) e, opcionalmente, `winget`,
  `choco`, `download`, `download_args`, `sha256`, `requires_admin`,
  `subcategory`, `tags` e `notes`.
- Descontinuados vão para `catalog/_retired.yaml` com `since`, `reason` e
  `replaced_by`; o validador impede que voltem ao catálogo ativo e exige que
  substitutos existam.
- Removidos por política ficam registrados em `catalog/_removed.yaml` apenas
  para auditoria.
- Kits ficam em `catalog/kits/*.yaml` e referenciam IDs do catálogo.
- `docs/Menu_Principal.md` e `docs/MIGRACAO.md` são gerados pelo importador.
- A verificação de links grava `catalog/link-status.json` e
  `docs/LINK-REPORT.md`; o CI semanal falha somente com links `broken`
  (404/410/DNS); `manual` (401/403/429/503) é revisado periodicamente.

## Consequências

- Positivas: revisão de PR vira diff legível; validação automática de schema,
  IDs, pacotes e links; app e documentação consomem a mesma fonte; legado fica
  rastreável em `tools/migrate/import_catalog.py`.
- Negativas: exige rodar o importador/validador antes do merge; arquivos YAML
  são mantidos por script (não editar `docs/Menu_Principal.md` manualmente).
