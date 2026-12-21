<!-- Documento gerado por tools/migrate/import_catalog.py. Não edite manualmente. -->
# Status do catálogo TechKit

| Métrica | Valor |
|---------|-------|
| Itens ativos | 149 |
| Categorias | 27 |
| Com winget | 74 (49%) |
| Com Chocolatey | 82 (55%) |
| Somente link oficial | 61 |
| Descontinuados registrados | 10 |
| Removidos por política | 23 |

## Cobertura por categoria

| Categoria | Itens | winget | choco | Só link |
|-----------|-------|--------|-------|---------|
| Acesso Remoto | 3 | 3 | 3 | 0 |
| Compactadores | 3 | 3 | 3 | 0 |
| Conversores de Vídeo | 1 | 0 | 1 | 0 |
| Criação de Discos Virtuais | 1 | 0 | 0 | 1 |
| Desfragmentadores de Discos | 2 | 1 | 1 | 1 |
| Diagnóstico de Hardware e CPU | 9 | 8 | 8 | 0 |
| Ferramentas de Android & iOS | 4 | 4 | 1 | 0 |
| Ferramentas de Bancos de Dados | 3 | 3 | 3 | 0 |
| Ferramentas de Codecs e Java | 5 | 4 | 4 | 1 |
| Ferramentas de Comunicação | 3 | 2 | 2 | 1 |
| Criação de Sistemas Bootáveis | 5 | 2 | 3 | 2 |
| Ferramentas de Desenvolvimento | 11 | 10 | 10 | 0 |
| Desinstalação de Softwares | 2 | 2 | 2 | 0 |
| Ferramentas de Downloads | 2 | 2 | 2 | 0 |
| Ferramentas de Drivers | 9 | 2 | 3 | 6 |
| Editores Gráficos | 2 | 2 | 2 | 0 |
| Ferramentas de FTP | 2 | 1 | 2 | 0 |
| Leitores de PDF | 2 | 2 | 2 | 0 |
| Navegadores | 7 | 7 | 6 | 0 |
| Otimizações do Windows | 28 | 5 | 5 | 23 |
| Players | 4 | 4 | 4 | 0 |
| Ferramentas de Redes | 6 | 0 | 2 | 4 |
| Ferramentas de Segurança | 13 | 4 | 9 | 4 |
| Suítes de Escritório | 2 | 2 | 2 | 0 |
| Ferramentas de Suporte TI | 6 | 0 | 0 | 6 |
| Virtualização de Sistemas Operacionais | 2 | 1 | 2 | 0 |
| Sistemas Operacionais | 12 | 0 | 0 | 12 |

## Itens mantidos em observação

- **Dism++**: último release em 2023; mantido com aviso de baixa manutenção.
- **Speccy / CCleaner**: ainda mantidos pela Piriform/Gen Digital, porém com ofertas
  comerciais no instalador; o winget/choco evita o instalador casado quando possível.
- **Driver SDI**: usar Snappy Driver Installer Origin; DriverPack foi retirado.
- **.NET Desktop Runtime 10 / Temurin 25 JRE**: versões LTS atuais.
- **WhatsApp Desktop**: sem ID winget/choco confiável verificado; abre o link oficial.

Os resultados de verificação de links ficam em `docs/LINK-REPORT.md` e
`catalog/link-status.json` (atualizados por `tools/linkcheck.py`).
