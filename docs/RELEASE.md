# Release e versionamento

O TechKit segue [SemVer 2.0.0](https://semver.org/lang/pt-BR/): `MAJOR.MINOR.PATCH`.
Enquanto o projeto estiver em `0.x`, mudanças incompatíveis incrementam `MINOR`.

## Fonte única da versão

A versão fica em `Directory.Build.props`:

```xml
<Version>0.2.0</Version>
```

Ela é aplicada automaticamente a todos os projetos (`Core`, `Presentation`, `CLI`,
`App` e testes). A CLI lê a versão do assembly (`AssemblyInformationalVersion`),
então `techkit version` e `techkit help` não têm texto fixo para manter.

Para lançar uma versão:

1. Atualize `CHANGELOG.md` (mova o conteúdo de `Unreleased` para `## [X.Y.Z] - AAAA-MM-DD`).
2. Ajuste `<Version>` em `Directory.Build.props`.
3. Rode a validação local (build, testes, catálogo).
4. Faça commit (`chore(release): vX.Y.Z`).
5. Crie e envie a tag anotada:

   ```bash
   git tag -a vX.Y.Z -m "TechKit vX.Y.Z"
   git push origin main
   git push origin vX.Y.Z
   ```

A tag `vX.Y.Z` **precisa** ser igual a `v<Version>`; o workflow falha antes de
publicar se houver divergência.

## Workflow de release

`.github/workflows/release.yml` dispara em tags `v*.*.*` e:

1. valida a tag contra `Directory.Build.props`;
2. publica `TechKit.exe` (WPF, single-file, self-contained, win-x64) com o
   catálogo ao lado no zip;
3. publica `techkit.exe` (CLI, single-file, self-contained, win-x64);
4. assina os dois executáveis com Authenticode **se** os secrets estiverem
   configurados;
5. gera `TechKit-app-win-x64.zip`, `TechKit-cli-win-x64.zip` e `SHA256SUMS.txt`;
6. cria a GitHub Release com os três arquivos.

## Assinatura Authenticode (opcional)

Configure em **Settings → Secrets and variables → Actions**:

| Secret | Conteúdo |
|---|---|
| `SIGNING_PFX_BASE64` | certificado de assinatura de código `.pfx` em Base64 (`base64 -w0 cert.pfx` ou `[Convert]::ToBase64String([IO.File]::ReadAllBytes("cert.pfx"))`) |
| `SIGNING_PFX_PASSWORD` | senha do `.pfx` |

Com os dois secrets presentes, o workflow usa o `signtool.exe` do Windows SDK
do runner (`windows-latest`), assina com SHA-256 e timestamp da DigiCert e roda
`signtool verify /pa`. Sem eles, o release é publicado **sem assinatura** e o
workflow emite um aviso (`::warning::`). O `.pfx` é gravado apenas em
`$RUNNER_TEMP` e removido no `finally`.

Para validar no Windows após baixar o release:

```powershell
Get-AuthenticodeSignature .\TechKit.exe
Get-AuthenticodeSignature .\techkit.exe
Get-FileHash .\TechKit-app-win-x64.zip -Algorithm SHA256
Get-FileHash .\TechKit-cli-win-x64.zip -Algorithm SHA256
```

Compare os hashes com `SHA256SUMS.txt` e a assinatura com o certificado
esperado.

## Validação antes da tag

```bash
export DOTNET_ROOT="$HOME/.dotnet"; export PATH="$HOME/.dotnet:$PATH"
dotnet build src/TechKit.Cli/TechKit.Cli.csproj -c Release
dotnet build src/TechKit.App/TechKit.App.csproj -c Release -p:EnableWindowsTargeting=true
dotnet test tests/TechKit.Core.Tests/TechKit.Core.Tests.csproj -c Release
dotnet test tests/TechKit.Presentation.Tests/TechKit.Presentation.Tests.csproj -c Release
dotnet test tests/TechKit.Cli.Tests/TechKit.Cli.Tests.csproj -c Release
dotnet run --project src/TechKit.Cli -c Release --no-build -- validate
python3 tools/migrate/validate_catalog.py
```

No Windows, execute também o [checklist de smoke test](SMOKE-TEST.md).
