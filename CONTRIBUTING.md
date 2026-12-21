# Contribuindo com o TechKit

Obrigado pelo interesse! Este projeto segue práticas simples de engenharia:
PRs pequenos, mudanças verificáveis e nada destrutivo sem aprovação.

## Fluxo de trabalho

1. Abra uma issue descrevendo o problema ou a melhoria.
2. Crie uma branch curta a partir de `main` (ex.: `feat/kits-ui`, `fix/link-foo`).
3. Faça commits no padrão [Conventional Commits](https://www.conventionalcommits.org/):
   - `feat:`, `fix:`, `docs:`, `chore:`, `ci:`, `test:`, `refactor:`.
4. Abra o PR preenchendo o checklist e aguarde o CI verde.

## Regras para o catálogo

- **Fonte única**: altere `catalog/*.yaml` ou, quando a mudança vier do legado,
  `tools/migrate/import_catalog.py` e rode o importador. Não edite
  `docs/Menu_Principal.md` à mão.
- Todo item precisa de `id` (slug único), `name` e `homepage` **https**.
- Preferência de instalação: `winget` → `choco` → link oficial.
- Não inclua links de TeraBox, ativadores, `bios-pw.org`, mirrors ou binários
  de terceiros.
- Software descontinuado sai do catálogo ativo e vai para `catalog/_retired.yaml`
  com `since`, `reason` e `replaced_by` apontando para itens existentes.
- Kits ficam em `catalog/kits/*.yaml` e só podem referenciar itens do catálogo.

## Validação local

```bash
python3 -m pip install -r tools/requirements.txt
python3 tools/migrate/validate_catalog.py --check-packages
python3 tools/linkcheck.py

dotnet test tests/TechKit.Core.Tests/TechKit.Core.Tests.csproj -c Release
dotnet test tests/TechKit.Presentation.Tests/TechKit.Presentation.Tests.csproj -c Release
```

O build do app WPF (`src/TechKit.App`) exige Windows e roda no CI em
`windows-latest`.

## Estilo de código

- C# 14 / .NET 10, `Nullable enable`, `TreatWarningsAsErrors`, analyzers do SDK.
- `.editorconfig` define formatação e regras; nomes de testes em PascalCase
  (sem `_`).
- Async de ponta a ponta com `CancellationToken`; nunca `.Result`/`.Wait()`.
- Comentários breves em português apenas onde o "porquê" não é óbvio; nomes e
  APIs em inglês.

## Definition of Done

- [ ] Testes/validações verdes (`dotnet test`, `validate_catalog.py`).
- [ ] Documentação/relatórios regenerados quando o catálogo muda.
- [ ] Sem binários, segredos ou arquivos de build no diff.
- [ ] PR com descrição do problema, solução e riscos.
