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
- **Fase 2 — `TechKit.Core`**:
  - `CatalogLoader`, `CatalogData`, `CatalogLocator` e `CatalogValidator` (regras
    equivalentes ao validador Python).
  - `InstallStrategyResolver` (winget → Chocolatey → download → site),
    `PackageManagerCommands`, `ProcessRunner` e `SystemEnvironment`.
  - `SafeDownloader` (HTTPS, allowlist de hosts, redirecionamento revalidado,
    limite de tamanho, timeout, `.part` + rename, SHA-256 incremental).
  - `PowerShellSignatureVerifier` (Authenticode via PowerShell).
  - `InstallationService` (confirmação obrigatória para download, descarte de
    assinatura inválida, execução de instalador, kits com parada/continuação,
    logs estruturados em memória e JSONL).
  - `EnvironmentInspector` (diagnóstico de SO, privilégios, winget, Chocolatey).
- **CLI (`techkit`)**: `version`, `list`, `categories`, `search`, `kits`, `kit`,
  `show` (inclui descontinuados), `validate`, `doctor [--json]` e
  `install [--kit] [--manager] [--dry-run] [--yes] [--continue-on-error]`.
- **Testes**: 82 testes xUnit no Core cobrindo catálogo real e temporário,
  validador, resolução de estratégia, comandos, download seguro, assinatura,
  logs, atualizações winget, instalação via gerenciadores, confirmação,
  fallback ao site, kits e cancelamento.
- ADR 0003 (pipeline de instalação e downloads seguros).
- **Fase 3 — UI WPF MVVM**:
  - `TechKit.Presentation` (net10.0, testável em Linux): `MainViewModel`
    (catálogo filtrável, seleção, instalação item/kit, atualizações,
    atividade/log, cancelamento cooperativo), ViewModels de item/kit/log e
    serviços `IDialogService`, `IElevationService` e `IAppHost`.
  - `TechKit.App` WPF: janela com abas Catálogo, Kits, Atualizações e
    Atividade/Log; tema em `Resources/Theme.xaml`; composição por
    `Microsoft.Extensions.DependencyInjection`; `WpfDialogService`,
    `WindowsElevationService` (reinício via UAC) e `WpfAppHost`; catálogo
    copiado para output/publish.
  - Core: `IInstallationService`, `WingetUpdateService` (`upgrade --all` e
    `upgrade --id` com parser de tabela independente de idioma/ANSI),
    `OperationLogReader` (últimas linhas JSONL com leitura compartilhada).
  - **Testes de Presentation**: 20 testes xUnit com fakes (total 102 testes),
    cobrindo filtros, seleção, confirmação, dry-run, falhas, kits, cancelamento,
    log, atualizações, elevação e abertura de site.
- ADR 0004 (UI WPF MVVM com ViewModels testáveis).

### Changed

- Links quebrados/redirecionados corrigidos (TeamViewer, LibreOffice, Tor
  Browser, Sergei Strelec, Format Factory, Foxit, entre outros).
- Pacotes padronizados: IDs winget sem versão fixa (Firebird, PostgreSQL, XAMPP),
  `.NET Desktop Runtime 10`, Eclipse Temurin JRE 25, UniGetUI, Trellix Stinger.
- Fonte legada Python/Bat movida para `legacy/`, sem executáveis e sem a pasta
  de ativadores.
- CI agora executa os testes do Core e de Presentation; o release empacota o
  `TechKit.exe` junto com o diretório `catalog/`.
- Projeto `TechKit.App` deixou de ser placeholder e passou a referenciar
  `TechKit.Presentation`.

### Removed

- Links TeraBox (softwares pagos e ativadores) e `bios-pw.org`.
- Skype (substituído por Microsoft Teams), Defraggler, VMware Player Free,
  Authy Desktop, UNetbootin, ArgoUML, DVD Shrink, DriverPack e apps do win7games
  (registrados em `_retired.yaml`).

## [0.1.0] - 2026-12-21

Fase 0/1 entregue para revisão (sem release binário nesta etapa).
