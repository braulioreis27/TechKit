# TechKit

Instalador de softwares para **Windows**, leve e organizado, que unifica os
projetos legados **SystemTI** e **Projeto-Softwares** em um único aplicativo
C# / .NET 10 LTS + WPF (MVVM).

- **Instalação**: prioriza **winget** e **Chocolatey**; quando não existe pacote,
  abre o **site oficial** ou baixa o instalador de uma URL direta verificada.
- **Catálogo versionado**: `catalog/*.yaml` é a fonte única de verdade.
- **Confiabilidade**: descontinuados vão para `catalog/_retired.yaml` com motivo
  e substitutos; links são verificados semanalmente no CI.
- **Segurança**: sem TeraBox, ativadores ou binários redistribuídos; downloads
  apenas HTTPS e com verificação de assinatura/hash no app.
- **Licença**: GPL-3.0 OR LATER (veja [LICENSE](LICENSE)).

## Status

| Fase | Conteúdo | Situação |
|------|----------|----------|
| 0 | Estrutura do repositório, solução .NET 10, licença, CI e documentação | ✅ Concluída |
| 1 | Catálogo YAML (149 itens), kits, aposentados, relatórios de links e migração | ✅ Concluída |
| 2 | `TechKit.Core` (catálogo, winget/choco, downloads seguros, logs) + testes + CLI | ✅ Concluída |
| 3 | `TechKit.Presentation` + `TechKit.App` WPF MVVM (catálogo, kits, atualizações, log, elevação) | ✅ Concluída |
| 4 | CLI completa, release single-file assinado e documentação final | ✅ Concluída |

Relatórios e guias:

- [AGENTS.md](AGENTS.md) e [docs/PROJECT-CONTEXT.md](docs/PROJECT-CONTEXT.md) — guia de contexto para agentes de IA e mantenedores
- [RELEASE.md](docs/RELEASE.md) — versionamento, tag, assinatura e publicação

- [Menu_Principal.md](docs/Menu_Principal.md) — catálogo documentado
- [LINK-REPORT.md](docs/LINK-REPORT.md) — verificação dos 149 links oficiais
- [MIGRACAO.md](docs/MIGRACAO.md) — o que veio dos repositórios antigos, correções e remoções
- [STATUS.md](docs/STATUS.md) — cobertura de pacotes por categoria
- [SMOKE-TEST.md](docs/SMOKE-TEST.md) — checklist de validação manual no Windows
- [ADR 0001](docs/adr/0001-stack.md), [ADR 0002](docs/adr/0002-catalogo-yaml.md),
  [ADR 0003](docs/adr/0003-instalacao.md) e [ADR 0004](docs/adr/0004-ui-mvvm.md)

## Estrutura do repositório

```text
catalog/                 catálogo YAML (*.yaml), _retired.yaml, _removed.yaml, link-status.json
catalog/kits/            perfis de instalação em lote
docs/                    documentação gerada e ADRs
legacy/                  fontes Python/Bat antigas (somente referência, sem executáveis)
src/TechKit.Core/        domínio: catálogo, pacotes, instalação, downloads, logs, atualizações
src/TechKit.Presentation/ ViewModels MVVM, serviços de diálogo/elevação, formatação
src/TechKit.Cli/         interface de linha de comando
src/TechKit.App/         aplicativo WPF (views, tema, DI, implementações Windows)
tests/                   testes unitários (Core/CLI e Presentation)
tools/                   migração, validação do catálogo e linkcheck (Python)
.github/workflows/       CI, linkcheck semanal e release
```

## Pré-requisitos

- **Windows 10/11** para executar/compilar o app WPF (o build WPF não roda em Linux).
- **.NET SDK 10.0** para compilar Core, CLI e testes (Linux ou Windows).
- **Python 3.10+** com `PyYAML` para os scripts de catálogo.

## Como compilar

```bash
# Core, Presentation, CLI e testes (Linux ou Windows)
dotnet restore src/TechKit.Cli/TechKit.Cli.csproj
dotnet restore tests/TechKit.Core.Tests/TechKit.Core.Tests.csproj
dotnet restore tests/TechKit.Presentation.Tests/TechKit.Presentation.Tests.csproj
dotnet restore tests/TechKit.Cli.Tests/TechKit.Cli.Tests.csproj
dotnet build src/TechKit.Cli/TechKit.Cli.csproj -c Release --no-restore
dotnet build src/TechKit.Presentation/TechKit.Presentation.csproj -c Release --no-restore
dotnet test tests/TechKit.Core.Tests/TechKit.Core.Tests.csproj -c Release --no-restore
dotnet test tests/TechKit.Presentation.Tests/TechKit.Presentation.Tests.csproj -c Release --no-restore
dotnet test tests/TechKit.Cli.Tests/TechKit.Cli.Tests.csproj -c Release --no-restore

# App WPF (somente Windows; em Linux apenas valida compilação)
dotnet build src/TechKit.App/TechKit.App.csproj -c Release -p:EnableWindowsTargeting=true
```

O build do app copia `catalog/` para o diretório de saída, então o executável
encontra o catálogo ao lado de si (ou via `TECHKIT_CATALOG` / `--catalog` no CLI).

## App WPF

O executável `TechKit.exe` abre a janela principal com quatro abas:

- **Catálogo**: filtro por categoria, busca (nome, id, categoria, pacote, tags,
  notas), seleção múltipla, `Simulação (--dry-run)` no cabeçalho (vale para
  todas as abas), coluna **Admin** para itens que exigem administrador, status
  individual e link para o site oficial.
- **Kits**: perfis `essenciais-clientes`, `perfil-br` e `perfil-servidor` com
  instalação em lote; itens ausentes no catálogo aparecem destacados.
- **Atualizações**: consulta `winget upgrade`, atualização individual ou de
  todos os pacotes via winget (com confirmação e log).
- **Atividade e Log**: eventos da sessão e últimas 200 operações gravadas em
  `%LOCALAPPDATA%\TechKit\logs\operations.jsonl`.

Confirmações de download direto, abertura de site e atualizações usam diálogos
modais; downloads só ocorrem após confirmação e verificação SHA-256/assinatura
Authenticode. Itens que exigem administrador podem ser instalados reiniciando o
app via UAC pelo botão **Executar como administrador**; sem elevação, a UI avisa
antes de prosseguir. Antes de cada release, siga o
[checklist de validação manual no Windows](docs/SMOKE-TEST.md).

## CLI

A CLI funciona sem interface gráfica (útil para scripts e diagnóstico):

```bash
# Catálogo
dotnet run --project src/TechKit.Cli -- list
dotnet run --project src/TechKit.Cli -- list --category comunicacao
dotnet run --project src/TechKit.Cli -- search teams
dotnet run --project src/TechKit.Cli -- show skype
dotnet run --project src/TechKit.Cli -- kits
dotnet run --project src/TechKit.Cli -- kit essenciais-clientes

# Diagnóstico e validação
dotnet run --project src/TechKit.Cli -- doctor
dotnet run --project src/TechKit.Cli -- validate

# Instalação (winget → Chocolatey → download → site oficial)
dotnet run --project src/TechKit.Cli -- install --dry-run google-chrome 7-zip
dotnet run --project src/TechKit.Cli -- install google-chrome 7-zip --yes
dotnet run --project src/TechKit.Cli -- install --kit essenciais-clientes --yes
dotnet run --project src/TechKit.Cli -- install whatsapp --manager site

# Atualizações via winget (upgrade ou update)
dotnet run --project src/TechKit.Cli -- upgrade
dotnet run --project src/TechKit.Cli -- upgrade --json
dotnet run --project src/TechKit.Cli -- upgrade --id Mozilla.Firefox
dotnet run --project src/TechKit.Cli -- upgrade --all --yes
```

`--dry-run` mostra o plano sem executar nada. Downloads diretos exigem confirmação
explícita (`--yes` ou resposta no terminal) e só são executados após verificar
SHA-256 e/ou assinatura Authenticode; o log estruturado fica em
`%LOCALAPPDATA%\TechKit\logs\operations.jsonl` (JSONL).

`upgrade` sem opções apenas lista as atualizações disponíveis (`--json` para
script). `--all` e `--id <pacote>` (ou o id posicional) aplicam atualizações e
pedem confirmação no terminal, a menos que `--yes` seja informado. As operações
também são gravadas no mesmo log JSONL do app.

A versão exibida por `techkit version` vem de `Directory.Build.props`; o
processo de tag e assinatura do release está em [docs/RELEASE.md](docs/RELEASE.md).

## Catálogo em YAML

Cada arquivo `catalog/<categoria>.yaml` segue o formato:

```yaml
id: comunicacao
name: Ferramentas de Comunicação
items:
  - id: microsoft-teams
    name: Microsoft Teams
    homepage: https://www.microsoft.com/pt-br/microsoft-teams/free
    winget: Microsoft.Teams
    choco: microsoft-teams.install
```

Campos opcionais: `download`, `download_args`, `sha256`, `requires_admin`,
`subcategory`, `notes`, `tags`.

- `catalog/_retired.yaml` lista os descontinuados (fora do app) com `since`,
  `reason` e `replaced_by`.
- `catalog/_removed.yaml` registra o que saiu por política (TeraBox, ativadores,
  bios-pw.org) para auditoria.
- `catalog/kits/*.yaml` definem os perfis de instalação.

## Ferramentas do catálogo

```bash
python3 -m pip install -r tools/requirements.txt

# Regerar catálogo, kits e docs a partir do Menu_Principal.md legado
# (por padrão lê ../SystemTI/Sofwares/Menu_Principal.md; use --source-md para outro caminho)
python3 tools/migrate/import_catalog.py

# Validar schema, IDs, links proibidos, kits e (opcional) pacotes Chocolatey
python3 tools/migrate/validate_catalog.py --check-packages

# Verificar links oficiais e gerar docs/LINK-REPORT.md + catalog/link-status.json
python3 tools/linkcheck.py --fail-on-broken
```

## Regras editoriais

- Links sempre `https://` e da fonte oficial do fabricante.
- IDs winget sem versão fixa (exceções documentadas no validador).
- Proibido: TeraBox, ativadores (MAS/massgrave), `bios-pw.org` e binários de terceiros.
- Itens sem winget/choco continuam válidos pelo link oficial; itens descontinuados
  não ficam no catálogo ativo.

## Legado

As fontes antigas (`my_softwares_dev.py`, versão anterior e os `.bat`) foram
copiadas para `legacy/` apenas para consulta e rastreabilidade. Nenhum `.exe`,
`.rar` ou `.zip` foi trazido, e a pasta de ativadores do legado Bat foi omitida.
Os repositórios `SystemTI` e `Projeto-Softwares` permanecem intactos.

## Contribuição e segurança

Veja [CONTRIBUTING.md](CONTRIBUTING.md) e [SECURITY.md](SECURITY.md).
Commits seguem Conventional Commits; releases seguem SemVer 2.0.0 e o histórico
de mudanças fica em [CHANGELOG.md](CHANGELOG.md).
