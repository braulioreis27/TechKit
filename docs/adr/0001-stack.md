# ADR 0001 - Stack do TechKit

- **Status**: aceita
- **Data**: 2026-12-21

## Contexto

O TechKit unifica dois projetos legados (um menu Markdown com comandos
winget/choco e um app console Python) em um aplicativo Windows com interface
gráfica, instalação via gerenciadores de pacotes e fallback para download
oficial. O projeto precisa ser leve, de fácil manutenção, com testes e
distribuição simples para técnicos de TI.

## Decisão

- **Linguagem/plataforma**: C# 14 / .NET 10 LTS (suporte até novembro de 2028).
- **UI**: WPF com MVVM usando `CommunityToolkit.Mvvm`.
- **Dados**: arquivos YAML (`YamlDotNet`) versionados no repositório.
- **Testes**: xUnit; lógica de instalação isolada de `IProcessRunner` para
  rodar em Linux/CI sem tocar no sistema.
- **Distribuição**: publish self-contained single-file `win-x64`
  (`PublishSingleFile` + compressão; WPF não suporta trimming, trade-off aceito
  e medido na Fase 4).
- **Ferramentas de catálogo**: Python 3 com PyYAML para importar o legado,
  validar e verificar links no CI.
- **Licença**: GPL-3.0 (herdada do repositório SystemTI).

## Consequências

- Positivas: tipagem forte, analisadores, async nativo, um único CI para
  Windows e Linux (Core/CLI/testes), distribuição sem instalador de runtime.
- Negativas: build WPF exige Windows (CI `windows-latest`); artefato
  self-contained fica na casa das dezenas de MB; scripts Python continuam
  necessários para a fase de curadoria do catálogo.
