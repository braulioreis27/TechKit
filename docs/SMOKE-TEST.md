# Checklist de validação manual — TechKit.App (Windows)

Os testes automatizados cobrem Core, Presentation e CLI em Linux. O app WPF
(XAML, tema, UAC, diálogos modais e `DataGrid`) precisa ser validado em um
Windows 10/11 real antes de cada release. Marque cada item com o resultado.

## Preparação

- [ ] `dotnet build src/TechKit.App/TechKit.App.csproj -c Release -p:EnableWindowsTargeting=true` sem avisos.
- [ ] `TechKit.exe` abre com o ícone da aplicação e o catálogo ao lado (`catalog/`).
- [ ] `%LOCALAPPDATA%\TechKit\logs\operations.jsonl` é criado após a primeira operação.
- [ ] `techkit version` exibe `0.2.0` (ou a versão atual de `Directory.Build.props`).
- [ ] Abrir com o catálogo ausente exibe mensagem de erro clara e encerra sem travar.

## Catálogo

- [ ] Aba **Catálogo** lista os 149 itens e o resumo do cabeçalho confere.
- [ ] Filtro por categoria e busca (nome, id, categoria, pacote, tags, notas) combinam corretamente.
- [ ] **Selecionar visíveis** / **Limpar seleção** atualizam o contador e os botões.
- [ ] Checkbox **Simulação (não executar)** no cabeçalho aparece em todas as abas; com ela marcada, nada é executado.
- [ ] Coluna **Admin** aparece apenas nos itens que exigem administrador.
- [ ] Botão **Site** pede confirmação; ao recusar, o navegador não abre; ao confirmar, abre a homepage oficial.
- [ ] Botão **Instalar selecionados** desabilita durante a operação; barra de progresso e botão **Cancelar** funcionam.
- [ ] Itens `requires_admin` selecionados sem elevação exibem o aviso antes de continuar.

## Kits

- [ ] Aba **Kits** mostra os três perfis com descrição e itens.
- [ ] Um kit com item ausente no catálogo mostra o aviso em vermelho e reporta falha explícita ao instalar.
- [ ] Instalar um kit em **Simulação** não executa nada e marca os itens como *Simulado*.

## Atualizações

- [ ] Aba **Atualizações** mostra a mensagem inicial e **Verificar atualizações** consulta o `winget`.
- [ ] Sem `winget` instalado, a aba exibe aviso informativo (sem erro fatal).
- [ ] Em uma máquina com pacotes desatualizados, a tabela lista nome, pacote, versões, origem e o botão **Atualizar**.
- [ ] **Atualizar tudo** e **Atualizar** individual pedem confirmação; recusar não executa nada.
- [ ] Falha do `winget` mostra diálogo de erro e é registrada no log.

## CLI (`techkit.exe`)

- [ ] `techkit version` exibe a versão de `Directory.Build.props` e `techkit help` lista `upgrade`/`update`.
- [ ] `techkit upgrade` lista atualizações (ou informa que não há / que o winget não está disponível).
- [ ] `techkit upgrade --json` gera JSON válido.
- [ ] `techkit upgrade --all` e `techkit upgrade --id <pacote>` pedem confirmação; `--yes` pula a pergunta.
- [ ] Operações de upgrade aparecem no mesmo `operations.jsonl` do app.
- [ ] `techkit upgrade --all --yes` em máquina com pacotes desatualizados atualiza e retorna código 0.

## Atividade e Log

- [ ] Aba **Atividade e Log** mostra os eventos da sessão (mais recentes primeiro) e o histórico JSONL.
- [ ] **Recarregar log** lê novas entradas gravadas pelo app e por execuções da CLI.
- [ ] Log é limitado a 200 linhas por carga e linhas corrompidas são ignoradas.

## Elevação e segurança

- [ ] Botão **Executar como administrador** reinicia via UAC e encerra a instância antiga; o rótulo muda para **Administrador**.
- [ ] Cancelar o UAC mantém o app aberto com mensagem clara.
- [ ] Download direto exige confirmação explícita e só executa após verificação de SHA-256/assinatura; arquivo inválido é descartado.
- [ ] Fechar a janela durante uma operação não deixa processos órfãos.
