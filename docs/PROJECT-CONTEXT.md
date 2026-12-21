# Contexto do projeto TechKit

Documento de referência para agentes de IA e novos mantenedores. O resumo
operacional e as regras rígidas estão em [AGENTS.md](../AGENTS.md); este arquivo
detalha arquitetura, fluxos, decisões e estado atual.

## Visão geral

- **Repositório**: https://github.com/braulioreis27/TechKit (licença GPL-3.0).
- **Objetivo**: instalador de softwares para Windows, leve e organizado, que
  unifica os projetos legados **SystemTI** e **Projeto-Softwares**.
- **Stack**: C# 14 / .NET 10 LTS, WPF com MVVM (`CommunityToolkit.Mvvm`), DI com
  `Microsoft.Extensions.DependencyInjection`, catálogo em YAML (`YamlDotNet`),
  CLI de console e ferramentas Python para o catálogo.
- **Estado**: Fases 0–4 concluídas. Versão atual `0.2.0`. Release `v0.2.0`
  publicada em 2026-12-21 com `TechKit-app-win-x64.zip` (57 MB),
  `TechKit-cli-win-x64.zip` (31 MB) e `SHA256SUMS.txt`, **sem assinatura
  Authenticode** (secrets de assinatura não configurados).
- **Histórico de commits** (principais): `95c7d6d` (fases 0–1), `0090c63`
  (fase 2), `ffee027` (fase 3), `4a5773b`/`af08dc9`/`d8a1567` (correções e docs
  da fase 3), `ebf9a30`/`d906862`/`4447109` (fase 4), `39872fa`/`44d6bad`
  (correções do workflow de release).

## Estrutura e responsabilidades

### `src/TechKit.Core` (net10.0)

Núcleo sem dependência de UI, testável em Linux.

| Área | Arquivos | Responsabilidade |
|---|---|---|
| Catálogo | `CatalogData.cs`, `Catalog/CatalogLoader.cs`, `CatalogLocator.cs`, `CatalogValidator.cs`, `CatalogCategory.cs`, `CatalogItem.cs`, `RetiredSoftware.cs`, `CatalogException.cs` | carregar YAML de categorias, kits, `_retired.yaml` e `_removed.yaml`; localizar o diretório do catálogo (`--catalog`, `TECHKIT_CATALOG`, pasta ao lado do executável); validar regras (IDs, links https, pacotes, kits, proibições) |
| Estratégia/pacotes | `Packages/InstallStrategyResolver.cs`, `PackageManagerCommands.cs` | decidir e montar comandos: winget → Chocolatey → download direto → site oficial |
| Processos/ambiente | `Abstractions/IProcessRunner.cs`, `ProcessRunner.cs`, `ISystemEnvironment.cs`, `SystemEnvironment.cs` | executar processos com `ArgumentList` (sem shell), detectar SO/executáveis/privilégios, abrir URLs |
| Instalação | `Installation/IInstallationService.cs`, `InstallationService.cs` | orquestrar instalação de item/kit, confirmação via callback, dry-run, progresso (`InstallProgress`/`InstallPhase`), fallback ao site, registro em log |
| Downloads | `Downloads/SafeDownloader.cs` | HTTPS, allowlist de hosts do catálogo, redirecionamento revalidado, limite de tamanho, timeout, `.part` + rename atômico, SHA-256 incremental |
| Segurança | `Security/ISignatureVerifier.cs` (`PowerShellSignatureVerifier`) | verificar assinatura Authenticode via PowerShell antes de executar instalador baixado |
| Log | `Logging/OperationLog.cs`, `OperationLogReader.cs` | `IOperationLog` (`InMemoryOperationLog`, `JsonLinesOperationLog`), entradas com operação, alvo, resultado, exit code, duração e detalhe; leitura das últimas N linhas com compartilhamento |
| Atualizações | `Updates/WingetUpdateService.cs` | `CheckUpdatesAsync`, `UpgradeAllAsync`, `UpgradePackageAsync`; parser da tabela do `winget upgrade` pela linha separadora + fallback por espaços que ignora cabeçalhos pt/en e linhas de resumo |
| Diagnóstico | `Diagnostics/EnvironmentInspector.cs` | relatório de SO, privilégios, winget, Chocolatey e catálogo (texto/JSON) |

Fluxo de instalação de um item:

1. `InstallStrategyResolver` escolhe o gerenciador (ou respeita `ForcedManager`).
2. Para download direto, chama `ConfirmAsync` com URL e SHA-256; sem confirmação
   retorna `Cancelled`. Baixa com `SafeDownloader`, valida SHA-256/assinatura e
   descarta o arquivo se inválido.
3. Executa o comando/instalador e reporta progresso em `IProgress<InstallProgress>`.
4. `InstallKitAsync` itera os IDs do kit; item ausente no catálogo vira
   `InstallResult` com `OperationOutcome.Failed` e detalhe
   `"Item do kit não encontrado no catálogo: '<id>'."` (sem exceção), respeitando
   `ContinueOnError`.
5. Cada operação é registrada em `IOperationLog` e reportada em
   `InstallPhase.Completed`/`Failed`.

### `src/TechKit.Presentation` (net10.0)

ViewModels e serviços de UI testáveis sem WPF.

- `ViewModels/MainViewModel.cs` — estado, propriedades observáveis, filtros,
  carga inicial (`InitializeAsync`), resumo do catálogo/descontinuados, comandos
  base. Parciais:
  - `MainViewModel.Catalog.cs` — comandos de instalação de selecionados/kit,
    seleção, site oficial, elevação e confirmação de itens administrativos.
  - `MainViewModel.Installation.cs` — `Cancel`, criação de `InstallOptions`,
    tratamento de progresso e aplicação do resumo dos resultados.
  - `MainViewModel.Updates.cs` — verificar/atualizar pacotes, log de
    atualizações, `RecordLog`.
  - `MainViewModel.Logs.cs` — `RefreshLogs` e carga do JSONL.
- `CatalogItemViewModel` — item exibido na grade: `IsSelected`, `Status`,
  `StatusDetail`, `PackagesSummary`, `CategoryName`, `RequiresAdmin`,
  `AdminLabel`, `Matches(termo)`.
- `KitViewModel` — definição + itens resolvidos + `MissingItemIds`/
  `HasMissingItems`/`MissingItemsDisplay`.
- `LogEntryViewModel` — linha do log.
- Serviços: `IDialogService` (confirmação de instalação, confirmação de ação,
  informação, erro), `IElevationService` (reiniciar elevado via UAC), `IAppHost`
  (encerrar app), `AppPaths` (caminho do log).
- `MainViewModel` recebe `Action<Action>? dispatch` para marshalling de UI;
  `DispatchedProgress<T>` usa o mesmo dispatcher. O construtor recebe catálogo,
  diretório do catálogo, serviços, caminho opcional do log, elevação, app host,
  `IOperationLog` opcional e dispatcher opcional.

### `src/TechKit.Cli` (net10.0, assembly `techkit`)

- `Program.cs` — parsing global (`--catalog`), ajuda, versão lida do assembly
  (`AssemblyInformationalVersion`), comandos `version`, `list`, `categories`,
  `search`, `kits`, `kit`, `show`, `validate`, `doctor [--json]`, `install` e
  `upgrade`/`update`.
- `InstallCommand.cs` — opções `--kit`, `--manager`, `--dry-run`, `--yes`,
  `--continue-on-error`, `--`; progresso no console; log JSONL; `Ctrl+C`
  cooperativo; resumo e código de saída.
- `UpgradeCommand.cs` — implementação testável (`UpgradeCommand.ExecuteAsync`)
  e wiring de console:
  - sem opções: verifica e lista atualizações (`--json` serializa);
  - `--all`: `winget upgrade --all` (confirmação salvo `--yes`);
  - `--id <pacote>` ou posicional: `winget upgrade --id <pacote>` (confirmação
    salvo `--yes`);
  - registra `updates-check`, `upgrade-all` ou `upgrade-package` no log; códigos
    de saída 0 (ok), 1 (falha/recusa), 2 (uso inválido via `CliUsageException`),
    130 (cancelado).
- `InternalsVisibleTo("TechKit.Cli.Tests")` permite testar `UpgradeCommand` e
  `CliVersion`.

### `src/TechKit.App` (net10.0-windows, WPF)

- `App.xaml.cs` — composição DI: `CatalogData`, `ISystemEnvironment`,
  `IProcessRunner`, `HttpClient`/`SafeDownloader`, `ISignatureVerifier`,
  `IInstallationService`, `IUpdateService`, `IDialogService` (WPF),
  `IElevationService` (Windows), `IAppHost`, `IOperationLog` (JSONL) e
  `MainViewModel` com `Action<Action>` para `Application.Current.Dispatcher`.
- `MainWindow.xaml` — abas **Catálogo**, **Kits**, **Atualizações** e
  **Atividade e Log**; cabeçalho com busca, categoria, checkbox **Simulação (não
  executar)**, resumo, privilégio e botão **Executar como administrador**; grade
  com coluna **Admin**; avisos de itens ausentes em kits.
- `MainWindow.xaml.cs` — code-behind fino; `OnLoaded` chama
  `InitializeAsync` (que trata erros de carga do histórico internamente).
- `Resources/Theme.xaml`, `Converters/BooleanToVisibilityConverter.cs`.
- `Services/WpfDialogService.cs`, `WindowsElevationService.cs` (reinício via
  UAC com `runas`), `WpfAppHost`.
- O `.csproj` copia `catalog/**/*.yaml` e `*.json` para output/publish.

### `catalog/` e `tools/`

- `catalog/<categoria>.yaml` — 27 categorias, 149 itens ativos; campos `id`,
  `name`, `homepage`, opcionais `winget`, `choco`, `download`, `download_args`,
  `sha256`, `requires_admin`, `subcategory`, `notes`, `tags`.
- `catalog/kits/*.yaml` — `essenciais-clientes`, `perfil-br`,
  `perfil-servidor`.
- `catalog/_retired.yaml` — 10 descontinuados com `since`, `reason`,
  `replaced_by`; `catalog/_removed.yaml` — 23 removidos por política;
  `catalog/link-status.json` — último resultado do linkcheck.
- `tools/migrate/import_catalog.py` — importa do `Menu_Principal.md` legado e
  regenera catálogo/kits/docs; `tools/migrate/validate_catalog.py` — validação
  equivalente à do C# (e opcionalmente pacotes Chocolatey com
  `--check-packages`); `tools/linkcheck.py` — verificação de links oficiais.

### `legacy/`

Fontes antigas Python/Bat copiadas apenas para consulta e rastreabilidade; sem
executáveis, sem `.rar`/`.zip` e sem a pasta de ativadores. Não é código ativo.

## Testes

- `tests/TechKit.Core.Tests` — 86 testes: catálogo real/temporário, validador,
  localizador, resolução de estratégia, comandos, download seguro, assinatura,
  logs, parser do winget (incluindo fallback e cabeçalhos), instalação por
  gerenciador, confirmação, fallback ao site, kits (sucesso, parada/continuação,
  item ausente) e cancelamento.
- `tests/TechKit.Presentation.Tests` — 27 testes com fakes (`TestSupport.cs`):
  filtros, seleção, confirmação, dry-run, falhas, kits (incluindo item ausente e
  resumo), itens administrativos, dispatch da UI, cancelamento, log (inclusive
  caminho inválido), atualizações, elevação, abertura de site, parâmetros nulos e
  `InitializeAsync`.
- `tests/TechKit.Cli.Tests` — 22 testes de `UpgradeCommand` (verificação, JSON,
  confirmação, `--all`, `--id`/posicional, falhas, log, argumentos inválidos) e
  da versão da CLI vinda do assembly.

## Integração contínua e release

- `.github/workflows/ci.yml` — em push/PR: job de catálogo
  (`validate_catalog.py --check-packages`), job .NET em Ubuntu (restore/build
  CLI+Presentation, testes Core+Presentation+CLI) e job WPF em `windows-latest`.
- `.github/workflows/catalog.yml` — semanal (segunda 06:00 UTC) e manual:
  valida catálogo, roda `linkcheck.py --fail-on-broken` e publica artefato com
  `docs/LINK-REPORT.md` e `catalog/link-status.json`.
- `.github/workflows/release.yml` — dispara em tags `v*.*.*`:
  1. valida que a tag `vX.Y.Z` é igual a `v<Version>` de `Directory.Build.props`;
  2. publica app WPF e CLI como single-file self-contained `win-x64`;
  3. assina os `.exe` com `signtool` (SHA-256 + timestamp DigiCert) **somente**
     se `SIGNING_PFX_BASE64` e `SIGNING_PFX_PASSWORD` existirem; senão emite
     `::warning::` e segue sem assinatura;
  4. empacota `TechKit-app-win-x64.zip`, `TechKit-cli-win-x64.zip` e gera
     `SHA256SUMS.txt`;
  5. cria a GitHub Release com `gh release create --generate-notes` (sem
     `--notes` simultâneo).
- Versão centralizada em `Directory.Build.props` (`<Version>0.2.0</Version>`).
  A CLI lê `AssemblyInformationalVersion` e remove metadados após `+`.
- Fluxo de release, secrets e verificação de hashes/assinatura:
  [docs/RELEASE.md](RELEASE.md).
- Validação manual obrigatória no Windows: [docs/SMOKE-TEST.md](SMOKE-TEST.md).

## Decisões arquiteturais (ADRs)

- `0001-stack.md` — .NET 10, WPF MVVM, Core/CLI/App, Python para catálogo.
- `0002-catalogo-yaml.md` — YAML como fonte única, validação em C# e Python.
- `0003-instalacao.md` — pipeline winget → Chocolatey → download seguro → site,
  confirmação obrigatória, verificação de assinatura/hash, log JSONL.
- `0004-ui-mvvm.md` — ViewModels testáveis em Linux, WPF fino, DI, diálogos
  modais para confirmações (incluindo site oficial e atualizações).

## Problemas já corrigidos que não podem voltar

1. **Kit com item inexistente** lançava `KeyNotFoundException` e o total do
   resumo ficava errado; agora é falha explícita por item e a UI mostra o aviso.
2. **Parser do winget** no fallback sem separador interpretava o cabeçalho como
   atualização; agora ignora cabeçalhos pt/en e linhas de resumo.
3. **`requires_admin`** não aparecia na UI; agora há coluna **Admin** e
   confirmação antes de instalar sem elevação.
4. **Botão Site** abria a URL sem confirmação; agora usa `IDialogService`.
5. **Token de cancelamento** na recarga final do log marcava operação concluída
   como cancelada; agora usa `CancellationToken.None`.
6. **`InitializeAsync`** deixava exceções escaparem; agora captura e mostra
   mensagem.
7. **Dry-run** só existia na aba Catálogo; agora fica no cabeçalho e vale para
   kits também.
8. **Release**: `--notes` + `--generate-notes` era conflitante; nomes de assets
   `TechKit-win-x64.zip` e `techkit-win-x64.zip` colidiam por diferença apenas
   de caixa (GitHub trata como iguais) causando `HTTP 404` no upload. Corrigido
   para `TechKit-app-win-x64.zip` e `TechKit-cli-win-x64.zip`.
9. **Indentação do `switch`** da CLI estava fora do padrão do `dotnet format`.

## Pendências e próximos passos

- Executar o checklist de `docs/SMOKE-TEST.md` em um Windows real (WPF, UAC,
  `MessageBox`, `winget upgrade` sem atualizações, layout/tema, coluna Admin,
  download direto inválido, CLI `upgrade`).
- Configurar certificado de assinatura de código (PFX/Azure Trusted Signing) e
  publicar uma release assinada; hoje a `v0.2.0` está sem assinatura.
- Revisar e mergear (ou fechar) as branches/PRs do Dependabot no GitHub; rodar
  build/testes antes.
- Melhorias possíveis: instalador/MSI ou pacote winget do TechKit, mais testes
  de integração no Windows, evolução do catálogo e dos kits.
- O repositório não tem `origin` acessível por credencial no ambiente do agente;
  o dono publica manualmente (`git push`/tag) ou autoriza explicitamente.
