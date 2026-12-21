# Política de Segurança

## Versões suportadas

Apenas a versão mais recente do TechKit recebe correções de segurança.

## Como reportar

Não abra issue pública para vulnerabilidades. Use o canal privado de
*Security Advisories* do GitHub no repositório
`braulioreis27/TechKit`, informando:

- versão afetada e sistema operacional;
- passos de reprodução ou prova de conceito;
- impacto estimado.

Retorno inicial em até 7 dias; correções críticas têm prioridade.

## Modelo de amenazas (resumo)

Principais superfícies de risco do TechKit:

| Ameaça (STRIDE) | Vetor | Mitigação |
|-----------------|-------|-----------|
| Tampering | Catálogo YAML adulterado | Validação no CI, revisão em PR, denylist de hosts, links https |
| Spoofing | Site falso / redirecionamento | Somente URLs oficiais do catálogo; linkcheck semanal; confirmação explícita antes de executar |
| Information Disclosure | Execução de processos com privilégio | App inicia como usuário comum; elevação só via UAC sob ação explícita do usuário quando `requires_admin` |
| Elevation of Privilege | Comandos winget/choco injetados | `ProcessStartInfo.ArgumentList`, nunca concatenação de shell |
| Denial of Service | Download grande/malicioso | Limite de tamanho, timeout, `.part` + rename, verificação de hash/assinatura |
| Repudiation | Falha silenciosa | Log estruturado por operação com exit code e duração |

## Regras do projeto

- Não redistribuir binários de terceiros.
- Downloads apenas por HTTPS, de hosts presentes no catálogo, com verificação
  de assinatura Authenticode (e SHA-256 quando disponível) antes de executar.
- O app nunca executa um instalador baixado sem confirmação do usuário.
- Ações administrativas (elevação, `winget upgrade --all`) exigem confirmação
  explícita na interface.
- Segredos e tokens ficam fora do repositório (GitHub Actions usa
  `GITHUB_TOKEN` com permissão mínima).
- Dependências passam por Dependabot e revisão manual antes de merge.
