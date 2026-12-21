# Changelog

Todas as mudanças notáveis deste projeto serão documentadas aqui.

O formato segue [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e
o projeto adere a [SemVer 2.0.0](https://semver.org/lang/pt-BR/).

## [Unreleased]

## [0.2.0] - 2026-12-21

### Added

- Estrutura do repositório TechKit (solução .NET 10, Core/CLI/App WPF/esqueleto de testes).
- Catálogo YAML inicial com 149 itens ativos em 27 categorias (importado do
  `Menu_Principal.md` do SystemTI + extras do app Python legado).
- 3 kits de instalação: `essenciais-clientes`, `perfil-br` e `perfil-servidor`.
- `catalog/_retired.yaml` com 10 softwares descontinuados e seus substitutos.
- `catalog/_removed.yaml` com 23 itens removidos por política (TeraBox, ativadores, bios-pw.org).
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
- **Testes**: 86 testes xUnit no Core cobrindo catálogo real e temporário,
  validador, resolução de estratégia, comandos, download seguro, assinatura,
  logs, atualizações winget (incluindo fallback sem separador), instalação via
  gerenciadores, confirmação, fallback ao site, kits (inclusive item ausente) e
  cancelamento.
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
  - **Testes de Presentation**: 27 testes xUnit com fakes (total 113 testes),
    cobrindo filtros, seleção, confirmação, dry-run, falhas, kits, itens
    administrativos, dispatch da UI, cancelamento, log, atualizações, elevação e
    abertura de site.
- ADR 0004 (UI WPF MVVM com ViewModels testáveis).
- **Fase 4 — CLI completa e release**:
  - Comandos `upgrade`/`update` na CLI: verificação (`--json`), atualização de
    pacote (`--id <pacote>` ou id posicional) e de todos (`--all`), com
    confirmação no terminal (`--yes` para pular) e registro no log JSONL.
  - `TechKit.Cli.Tests` com 22 testes xUnit para parsing, confirmação, falhas,
    log e versão (total: 135 testes com Core e Presentation).
  - Versão centralizada em `Directory.Build.props` (`0.2.0`), lida do assembly
    pela CLI (`techkit version`/`help`).
  - `release.yml` valida a tag `vX.Y.Z` contra a versão, publica app e CLI
    single-file self-contained, assina com Authenticode quando
    `SIGNING_PFX_BASE64`/`SIGNING_PFX_PASSWORD` estão configurados (senão emite
    aviso) e gera `SHA256SUMS.txt` para os dois zips.
  - Guia [docs/RELEASE.md](docs/RELEASE.md) com fluxo de tag, secrets e
    verificação de assinatura/hash.

### Fixed

- Kit com item ausente no catálogo deixa de lançar exceção: o `InstallationService`
  reporta falha explícita por item, a aba Kits exibe o aviso e o resumo usa a
  contagem correta.
- Fallback do parser de `winget upgrade` (sem linha separadora) ignora cabeçalhos
  localizados e linhas de resumo.
- Itens `requires_admin` agora têm coluna **Admin** na grade e confirmação antes
  de instalar sem elevação.
- Botão **Site** pede confirmação via `IDialogService` antes de abrir o navegador.
- Cancelamento durante a leitura final do log não marca mais como cancelada uma
  operação concluída.
- `InitializeAsync` não deixa mais exceções escaparem na carga do histórico.
- Simulação (dry-run) movida para o cabeçalho, valendo também para a aba Kits.
- `MainViewModel` dividido em arquivos parciais por responsabilidade e o
  diretório do catálogo deixou de ser registrado como `string` no DI.
- Assets do release renomeados para `TechKit-app-win-x64.zip` e
  `TechKit-cli-win-x64.zip`: os nomes anteriores diferiam apenas por
  maiúscula/minúscula e o GitHub os trata como iguais, causando `HTTP 404` no
  upload.
- Adicionados `AGENTS.md` e `docs/PROJECT-CONTEXT.md` com visão geral,
  arquitetura, comandos, regras e decisões para agentes de IA e mantenedores.

### Changed

- Links quebrados/redirecionados corrigidos (TeamViewer, LibreOffice, Tor
  Browser, Sergei Strelec, Format Factory, Foxit, entre outros).
- Pacotes padronizados: IDs winget sem versão fixa (Firebird, PostgreSQL, XAMPP),
  `.NET Desktop Runtime 10`, Eclipse Temurin JRE 25, UniGetUI, Trellix Stinger.
- Fonte legada Python/Bat movida para `legacy/`, sem executáveis e sem a pasta
  de ativadores.
- CI agora executa os testes do Core, Presentation e CLI; o release empacota o
  `TechKit.exe` junto com o diretório `catalog/` e o `techkit.exe` da CLI.
- Indentação do `switch` em `src/TechKit.Cli/Program.cs` normalizada
  (`dotnet format whitespace`).
- Projeto `TechKit.App` deixou de ser placeholder e passou a referenciar
  `TechKit.Presentation`.

### Removed

- Links TeraBox (softwares pagos e ativadores) e `bios-pw.org`.
- Skype (substituído por Microsoft Teams), Defraggler, VMware Player Free,
  Authy Desktop, UNetbootin, ArgoUML, DVD Shrink, DriverPack e apps do win7games
  (registrados em `_retired.yaml`).

## [0.1.0] - 2026-12-21

Fase 0/1 entregue para revisão (sem release binário nesta etapa).
