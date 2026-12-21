# ADR 0004 - UI WPF MVVM com ViewModels testáveis

- **Status**: aceita
- **Data**: 2026-12-21

## Contexto

A Fase 3 precisa entregar a interface gráfica (catálogo, kits, atualizações,
atividade/log e elevação) sem acoplar a lógica de apresentação ao WPF. O CI de
Linux não executa janelas WPF, então a maior parte do comportamento deve ser
testável em `net10.0` puro, deixando para o projeto WPF apenas views, estilos,
DI e implementações de borda (diálogos, UAC, dispatcher).

## Decisão

1. **Separação de projetos**:
   - `TechKit.Presentation` (`net10.0`, sem referências WPF) contém ViewModels
     (`MainViewModel`, `CatalogItemViewModel`, `KitViewModel`,
     `LogEntryViewModel`), serviços abstratos (`IDialogService`,
     `IElevationService`, `IAppHost`) e caminhos padrão (`AppPaths`).
   - `TechKit.App` (`net10.0-windows`, WPF) contém XAML, tema
     (`Resources/Theme.xaml`), conversores, composição via
     `Microsoft.Extensions.DependencyInjection` e implementações WPF:
     `WpfDialogService`, `WindowsElevationService` (`Verb=runas`) e
     `WpfAppHost`.
2. **MVVM com `CommunityToolkit.Mvvm` 8.4.2**: `[ObservableProperty]` e
   `[RelayCommand]` geram propriedades/comandos com `CanExecute`; operações
   longas compartilham um `CancellationTokenSource` cancelável pelo botão
   Cancelar e não executam em paralelo (`IsBusy`).
3. **Catálogo como fonte única**: o app carrega `CatalogData` com o
   `CatalogLoader` e copia `catalog/**/*.yaml` + `link-status.json` para o
   output/publish (itens `Content` com `Link`). O `CatalogLocator` encontra o
   catálogo em `catalog/` ao lado do executável, no repositório ou via
   `TECHKIT_CATALOG`/`--catalog`.
4. **Abas**:
   - **Catálogo**: filtro por categoria, busca (id, nome, categoria, pacote,
     tags, notas), seleção múltipla, `Simulação (--dry-run)`, status por item e
     botão do site oficial.
   - **Kits**: cartões com descrição, itens resolvidos e instalação do kit.
   - **Atualizações**: `WingetUpdateService` executa `winget upgrade` e faz
     parse da tabela por colunas delimitadas por linhas de traços (funciona com
     cabeçalhos localizados e códigos ANSI); atualizar pacote individual ou
     tudo exige confirmação modal.
   - **Atividade e Log**: eventos da sessão em memória e últimas 200 linhas do
     JSONL lidas por `OperationLogReader` com `FileShare.ReadWrite`, tolerante a
     linhas corrompidas.
5. **Confirmação e segurança**: `IDialogService` é a única porta para
   confirmações modais (download direto, abertura de site, atualizações) e
   mensagens de erro; `InstallOptions.ConfirmAsync` é ligado ao diálogo real.
   Instalações continuam usando o pipeline da ADR 0003 (hash, Authenticode,
   allowlist).
6. **Progresso thread-safe**: `DispatchedProgress<InstallProgress>` e o
   parâmetro `dispatch` do `MainViewModel` encaminham atualizações de progresso
   e mutações de `ObservableCollection` para o dispatcher WPF; nos testes o
   dispatch é direto.
7. **Elevação**: itens `requires_admin` exigem processo administrador; a UI
   oferece um botão que inicia uma nova instância com UAC (`runas`) e encerra a
   atual em caso de sucesso.
8. **Atualizações fora do fluxo de instalação**: `WingetUpdateService` executa
   `winget upgrade`; o `MainViewModel` registra verificação/upgrade no mesmo
   `IOperationLog` (JSONL) e a aba é atualizada a partir do arquivo.

## Consequências

- Positivas: 27 testes de ViewModel rodam em Linux (total 113 testes com o
  Core); o WPF fica fino e pode ser compilado/empacotado no CI Windows; o
  instalador single-file leva o catálogo junto. O `MainViewModel` é dividido em
  arquivos parciais (`Catalog`, `Installation`, `Updates`, `Logs`) para manter
  cada responsabilidade isolada sem alterar a API pública.
- Negativas: o WPF real ainda depende de validação manual/CI em Windows para
  layout, UAC e `MessageBox`; `MainViewModel` precisa repassar progresso pelo
  dispatcher para evitar exceções de thread cruzada; atualizações dependem
  exclusivamente do winget (quando ausente, a aba informa em vez de falhar).
