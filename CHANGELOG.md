# Changelog

Todas as mudanças notáveis deste projeto serão documentadas aqui.

O formato segue [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e
o projeto adere a [SemVer 2.0.0](https://semver.org/lang/pt-BR/).

## [Unreleased]

### Added

- Estrutura do repositório TechKit (solução .NET 10, Core/CLI/App WPF/esqueleto de testes).
- Catálogo YAML inicial com 149 itens ativos em 27 categorias (importado do
  `Menu_Principal.md` do SystemTI + extras do app Python legado).
- 3 kits de instalação: `essenciais-clientes`, `perfil-br` e `perfil-servidor`.
- `catalog/_retired.yaml` com 10 softwares descontinuados e seus substitutos.
- `catalog/_removed.yaml` com 25 itens removidos por política (TeraBox, ativadores, bios-pw.org).
- Ferramentas Python: `import_catalog.py`, `validate_catalog.py` e `linkcheck.py`.
- Relatórios gerados: `docs/Menu_Principal.md`, `docs/MIGRACAO.md`,
  `docs/STATUS.md`, `docs/LINK-REPORT.md` e `catalog/link-status.json`.
- Workflows de CI, linkcheck semanal e release single-file `win-x64`.
- ADRs 0001 (stack) e 0002 (catálogo YAML); README, CONTRIBUTING e SECURITY.

### Changed

- Links quebrados/redirecionados corrigidos (TeamViewer, LibreOffice, Tor
  Browser, Sergei Strelec, Format Factory, Foxit, entre outros).
- Pacotes padronizados: IDs winget sem versão fixa (Firebird, PostgreSQL, XAMPP),
  `.NET Desktop Runtime 10`, Eclipse Temurin JRE 25, UniGetUI, Trellix Stinger.
- Fonte legada Python/Bat movida para `legacy/`, sem executáveis e sem a pasta
  de ativadores.

### Removed

- Links TeraBox (softwares pagos e ativadores) e `bios-pw.org`.
- Skype (substituído por Microsoft Teams), Defraggler, VMware Player Free,
  Authy Desktop, UNetbootin, ArgoUML, DVD Shrink, DriverPack e apps do win7games
  (registrados em `_retired.yaml`).

## [0.1.0] - 2026-12-21

Fase 0/1 entregue para revisão (sem release binário nesta etapa).
