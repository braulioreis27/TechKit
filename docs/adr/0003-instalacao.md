# ADR 0003 - Pipeline de instalação e downloads seguros

- **Status**: aceita
- **Data**: 2026-12-21

## Contexto

O catálogo é a fonte única de softwares, mas cada item pode ter winget,
Chocolatey, URL de download direto e/ou apenas homepage oficial. A instalação
precisa ser previsível, testável sem tocar no sistema e segura contra links
adulterados, executáveis baixados sem verificação e injeção de comandos.

## Decisão

1. **Ordem de prioridade** (`InstallStrategyResolver`):
   `winget` (se disponível e o item tem ID) → `Chocolatey` (idem) →
   `download direto` (se o catálogo define `download`) → `site oficial`
   (`homepage`). O usuário pode forçar uma estratégia com `--manager`.
2. **Execução de processos** (`IProcessRunner` / `ProcessRunner`):
   `ProcessStartInfo.ArgumentList` (sem shell), timeout por processo (30 min na
   instalação, 20 s em `--version`), captura de stdout/stderr e código 124 em
   timeout / 127 quando o executável não existe.
3. **Comandos fixos** (`PackageManagerCommands`):
   - `winget install --id <id> --exact --silent --accept-package-agreements
     --accept-source-agreements --disable-interactivity`
   - `choco install <id> --yes --no-progress`
4. **Download direto** (`SafeDownloader`):
   - somente HTTPS e hosts derivados de `homepage`/`download` do próprio item;
   - redirecionamentos seguidos manualmente (máx. 5) e revalidados contra a
     allowlist de hosts;
   - limite de 2 GiB, timeout de 15 min, escrita em `.part` + rename atômico;
   - SHA-256 calculado incrementalmente durante o stream e comparado com o
     `sha256` do catálogo (quando presente).
5. **Verificação e confirmação** (`InstallationService`):
   - antes de baixar/executar, exige confirmação explícita do usuário
     (`InstallOptions.ConfirmAsync`); sem confirmação o download não acontece;
   - assinatura Authenticode via `Get-AuthenticodeSignature` do Windows
     PowerShell (caminho passado por variável de ambiente, nunca concatenado);
   - assinatura inválida → descarta o arquivo; sem `sha256` no catálogo, exige
     assinatura `Valid`; com `sha256` válido, aceita arquivo `NotSigned`/
     `Unsupported`; o instalador temporário é removido ao final;
   - itens `requires_admin` falham com mensagem clara se o processo não estiver
     elevado; a UI da Fase 3 oferece reinício via UAC (`Verb=runas`).
6. **Logs** (`IOperationLog`): cada operação vira um `OperationLogEntry`
   (timestamp UTC, operação, alvo, resultado, exit code, duração, detalhe).
   `InMemoryOperationLog` serve UI/testes; `JsonLinesOperationLog` grava JSONL
   com flush; a CLI grava em `%LOCALAPPDATA%\TechKit\logs\operations.jsonl`.
7. **Testabilidade**: `ISystemEnvironment`, `IProcessRunner` e
   `ISignatureVerifier` são abstrações injetadas; downloads são testados com
   `HttpMessageHandler` falso. Nenhum teste toca winget/choco ou a rede.

## Consequências

- Positivas: instalação determinística, auditável e testável em Linux; nenhum
  comando shell é montado por concatenação; downloads só ocorrem de hosts do
  catálogo e com confirmação; falhas retornam código e detalhe consistentes.
- Negativas: downloads diretos com redirecionamento para CDN em outro domínio
  exigem incluir o host no catálogo (decisão consciente de segurança); a
  verificação de assinatura depende do PowerShell no Windows; executar um
  instalador baixado com UI (sem `download_args`) pode bloquear a CLI até o
  usuário concluir o assistente (limite de 30 min).
