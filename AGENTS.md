# AGENTS.md — guia para agentes de IA

Este arquivo orienta qualquer agente de IA que for ler, corrigir ou evoluir o
TechKit. Leia também o [docs/PROJECT-CONTEXT.md](docs/PROJECT-CONTEXT.md) para
o detalhamento de arquitetura, decisões e pendências.

## O que é o projeto

TechKit é um instalador de softwares para **Windows**, em **C# 14 / .NET 10 LTS
+ WPF (MVVM)**, que unifica os projetos legados SystemTI e Projeto-Softwares.
O catálogo YAML (`catalog/`) é a fonte única de verdade. A instalação prioriza
**winget → Chocolatey → download direto verificado → site oficial**.

Estado atual: **Fases 0–4 concluídas**, versão **0.2.0**, release `v0.2.0`
publicado em https://github.com/braulioreis27/TechKit/releases/tag/v0.2.0
(sem assinatura Authenticode; secrets de assinatura ainda não configurados).

## Regras que não podem ser quebradas

- **Nunca** faça push, crie/mova tag ou publique release sem autorização
  explícita do dono. Commits locais são bem-vindos quando pedidos; a publicação
  no GitHub é feita pelo dono do repositório.
- **Nunca** commite segredos, tokens, `.pfx`, binários de build (`bin/`, `obj/`)
  ou executáveis.
- `TreatWarningsAsErrors=true`, `EnforceCodeStyleInBuild=true`,
  `AnalysisLevel=latest-recommended`, nullable habilitado. **Zero avisos** no
  build Release. Corrija a causa em vez de silenciar analyzer (suppressões só
  com `SuppressMessage` justificado, como já existe em `Program.cs`/ViewModel).
- Documentação, comentários e mensagens ao usuário em **pt-BR**; nomes e APIs em
  inglês. Comentários só onde o "porquê" não é óbvio.
- Async de ponta a ponta com `CancellationToken`; nunca `.Result`/`.Wait()`.
- Conventional Commits (`feat:`, `fix:`, `docs:`, `ci:`, `test:`, `refactor:`,
  `chore:`). SemVer 2.0.0; changelog em `CHANGELOG.md` (Keep a Changelog).
- Catálogo: altere `catalog/*.yaml` (nunca `docs/Menu_Principal.md` à mão).
  Links sempre `https` oficiais; proibido TeraBox, ativadores, `bios-pw.org`,
  mirrors e binários de terceiros. Descontinuado vai para `catalog/_retired.yaml`.
- Sempre rode a validação completa antes de afirmar que algo está pronto.

## Comandos essenciais

Se `dotnet` não estiver no `PATH`, use `export DOTNET_ROOT="$HOME/.dotnet";
export PATH="$HOME/.dotnet:$PATH"` (neste ambiente Linux o SDK fica aí).

```bash
# Build e testes (Linux ou Windows)
dotnet build src/TechKit.Cli/TechKit.Cli.csproj -c Release
dotnet build src/TechKit.Presentation/TechKit.Presentation.csproj -c Release
dotnet test tests/TechKit.Core.Tests/TechKit.Core.Tests.csproj -c Release
dotnet test tests/TechKit.Presentation.Tests/TechKit.Presentation.Tests.csproj -c Release
dotnet test tests/TechKit.Cli.Tests/TechKit.Cli.Tests.csproj -c Release

# WPF: no Linux só valida compilação; execução/UAC/diálogos exigem Windows
dotnet build src/TechKit.App/TechKit.App.csproj -c Release -p:EnableWindowsTargeting=true

# CLI
dotnet run --project src/TechKit.Cli -c Release --no-build -- validate
dotnet run --project src/TechKit.Cli -c Release --no-build -- doctor
dotnet run --project src/TechKit.Cli -c Release --no-build -- version

# Catálogo (Python 3.10+ com PyYAML; neste ambiente use /tmp/opencode/tk-venv)
python3 -m pip install -r tools/requirements.txt
python3 tools/migrate/validate_catalog.py
python3 tools/migrate/validate_catalog.py --check-packages   # requer rede
python3 tools/linkcheck.py

# Formatação
dotnet format whitespace TechKit.sln --verify-no-changes --no-restore
```

Contagem atual: **135 testes** (86 Core + 27 Presentation + 22 CLI).
Validação do catálogo: 149 itens ativos, 27 categorias, 3 kits, 10
descontinuados, 23 removidos; 74 itens com winget e 82 com Chocolatey.

## Mapa do repositório

```text
catalog/                     YAML por categoria + _retired.yaml + _removed.yaml + kits/
src/TechKit.Core/            domínio: catálogo, estratégia, instalação, downloads, logs, updates
src/TechKit.Presentation/    ViewModels MVVM + serviços (IDialogService, IElevationService, IAppHost, AppPaths)
src/TechKit.Cli/             CLI: Program.cs, InstallCommand.cs, UpgradeCommand.cs
src/TechKit.App/             WPF: App.xaml(.cs) DI, MainWindow.xaml(.cs), Theme.xaml, serviços Windows
tests/TechKit.Core.Tests/    86 testes
tests/TechKit.Presentation.Tests/ 27 testes (rodam em Linux)
tests/TechKit.Cli.Tests/     22 testes (InternalsVisibleTo no projeto da CLI)
tools/                       import_catalog.py, validate_catalog.py, linkcheck.py
docs/                        ADRs 0001–0004, STATUS, MIGRACAO, LINK-REPORT, SMOKE-TEST, RELEASE, PROJECT-CONTEXT
.github/workflows/           ci.yml, catalog.yml (linkcheck semanal), release.yml (tags v*.*.*)
legacy/                      fontes antigas Python/Bat (somente referência, sem executáveis)
```

Arquivos-chave:

- `Directory.Build.props` — `<Version>`, analyzers, metadados. **Fonte única da versão.**
- `src/TechKit.Core/Catalog/CatalogLoader.cs` / `CatalogValidator.cs` / `CatalogLocator.cs`
- `src/TechKit.Core/Installation/InstallationService.cs` — pipeline de instalação, confirmação, kit, log.
- `src/TechKit.Core/Downloads/SafeDownloader.cs` — HTTPS, allowlist, limite, timeout, `.part`, SHA-256.
- `src/TechKit.Core/Security/ISignatureVerifier.cs` — verificação Authenticode via PowerShell.
- `src/TechKit.Core/Updates/WingetUpdateService.cs` — `winget upgrade` + parser de tabela/fallback.
- `src/TechKit.Core/Logging/OperationLog.cs` / `OperationLogReader.cs` — JSONL em `%LOCALAPPDATA%\TechKit\logs\operations.jsonl`.
- `src/TechKit.Presentation/ViewModels/MainViewModel*.cs` — dividido em parciais por responsabilidade (`Catalog`, `Installation`, `Updates`, `Logs`); manter a API pública ao refatorar.
- `src/TechKit.App/App.xaml.cs` — composição DI; `MainWindow.xaml.cs` — code-behind fino.
- `docs/RELEASE.md` — fluxo de versão, tag, assinatura e secrets.
- `docs/SMOKE-TEST.md` — checklist manual obrigatório no Windows antes de release.

## Armadilhas e decisões já tomadas (não regredir)

- **Kit com item ausente**: `InstallationService.InstallKitAsync` reporta falha
  explícita por item (não lança `KeyNotFoundException`); `KitViewModel` expõe
  `MissingItemIds`/`HasMissingItems` e a UI mostra aviso. O resumo usa
  `kit.Definition.Items.Count` como total.
- **Parser do winget**: usa a linha separadora para achar colunas (independe do
  idioma) e tem fallback por espaços que ignora cabeçalhos em pt/en e linhas de
  resumo. Não quebrar os testes de `WingetUpdateServiceTests`.
- **`requires_admin`**: coluna **Admin** na grade e confirmação antes de
  instalar sem elevação; `MainViewModel.IsElevated` vem de `ISystemEnvironment`.
- **Botão Site**: pede confirmação via `IDialogService.ConfirmAsync` antes de
  abrir a URL.
- **Dry-run**: checkbox no cabeçalho, vale para Catálogo e Kits.
- **Log/cancelamento**: recargas finais do log usam `CancellationToken.None`
  para não marcar operação concluída como cancelada.
- **`InitializeAsync`**: captura qualquer exceção ao carregar histórico (com
  `SuppressMessage` justificado) e não impede a janela de abrir.
- **Dispatch da UI**: `MainViewModel` recebe `Action<Action>? dispatch`; coleções
  e progresso são mutados via `RunOnUi`. Teste `DispatchMarshalsCollectionMutationsAndProgress`
  cobre o marshalling.
- **Sem `string` solta no DI**: `App.xaml.cs` registra `CatalogData` e passa
  `catalogDirectory` capturado para o `MainViewModel`.
- **Release**: tag `vX.Y.Z` precisa bater com `<Version>` de
  `Directory.Build.props`. Assets **não podem** diferir só por maiúscula/minúscula
  (GitHub trata nomes como iguais e o upload falha com 404): usar
  `TechKit-app-win-x64.zip` e `TechKit-cli-win-x64.zip`. Não usar `--notes`
  junto com `--generate-notes` no `gh release create`.
- **Assinatura**: `release.yml` assina os dois `.exe` com `signtool` somente se
  `SIGNING_PFX_BASE64` e `SIGNING_PFX_PASSWORD` existirem; caso contrário emite
  aviso e publica sem assinatura. Nunca logar o conteúdo do PFX/senha.
- **Plataforma**: WPF, UAC, `MessageBox`, `winget` real e layout só podem ser
  validados em Windows. Em Linux, limite-se a compilar o WPF e rodar
  Core/Presentation/CLI/testes.

## Antes de concluir qualquer alteração

1. Build Release de CLI e WPF (com `EnableWindowsTargeting=true`) sem avisos.
2. Os três projetos de teste verdes.
3. `techkit validate` e `validate_catalog.py` (se mexeu no catálogo, também
   `import_catalog.py`/relatórios conforme `CONTRIBUTING.md`).
4. `dotnet format whitespace TechKit.sln --verify-no-changes --no-restore`.
5. Atualizar `CHANGELOG.md` (e docs/ADRs/README quando o comportamento ou o
   fluxo mudar).
6. `git status` limpo após commit; não deixar `bin/`, `obj/` ou segredos no diff.

## Pendências conhecidas / próximos passos possíveis

- Validação manual no Windows usando `docs/SMOKE-TEST.md` (principalmente
  `winget upgrade` sem atualizações, UAC, layout/tema e download direto com
  assinatura inválida).
- Configurar certificado de assinatura de código (secrets
  `SIGNING_PFX_BASE64`/`SIGNING_PFX_PASSWORD`) e publicar uma release assinada.
- Revisar/mergear as branches do Dependabot abertas no GitHub (ações e pacotes
  NuGet), rodando os testes antes.
- Possíveis melhorias futuras: empacotamento/instalador MSI ou winget do próprio
  TechKit, mais testes de integração no Windows e evolução do catálogo.

## Onde buscar contexto adicional

- `README.md` — visão geral, comandos, CLI, catálogo.
- `docs/PROJECT-CONTEXT.md` — contexto detalhado para agentes.
- `docs/adr/0001-stack.md` … `0004-ui-mvvm.md` — decisões arquiteturais.
- `docs/RELEASE.md` — versionamento, tag, assinatura e publicação.
- `docs/SMOKE-TEST.md` — checklist manual no Windows.
- `CHANGELOG.md` — histórico por versão.
