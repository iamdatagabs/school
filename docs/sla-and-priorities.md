# Matriz proposta de prioridade e SLA

Esta matriz é um ponto de partida demonstrativo. Os prazos devem ser aprovados pela organização e parametrizados por calendário, categoria, contrato e horário de atendimento antes de qualquer uso operacional.

| Prioridade | Exemplo de impacto | Primeira resposta (horas úteis) | Meta de resolução (horas úteis) |
|---|---|---:|---:|
| Critical | Risco à segurança ou interrupção de atividade essencial | 1 | 4 |
| High | Ambiente ou recurso importante indisponível | 4 | 16 |
| Normal | Degradação sem interrupção da operação | 8 | 40 |
| Low | Melhoria ou ajuste sem impacto imediato | 16 | 80 |

## Regras sugeridas
1. A prioridade deve considerar impacto, urgência, segurança e número de pessoas afetadas.
2. O prazo começa após a abertura válida do chamado.
3. O relógio de SLA deve respeitar calendário e horário de atendimento definidos pela rede.
4. O estado `Waiting` só pausa o SLA se houver motivo, responsável e evidência registrados.
5. Mudanças de prioridade devem guardar autor, data, valor anterior e justificativa.
6. Chamados críticos devem gerar escalonamento conforme a matriz de responsáveis.
7. O encerramento deve registrar solução aplicada e, quando necessário, aceite da unidade.

## Lacunas técnicas para SLA real
- [ ] Calendários de expediente por unidade e feriados.
- [ ] Eventos imutáveis de mudança de status/prioridade/atribuição.
- [ ] Cálculo de tempo útil e pausas justificadas.
- [ ] Política de escalonamento e notificações.
- [ ] Relatórios de cumprimento por período, unidade e categoria.
- [ ] Testes de fronteira de calendário, fuso horário e horário de verão.

## Vocabulário
- **SLA:** acordo de nível de serviço.
- **Primeira resposta:** primeira ação humana registrada pela equipe responsável.
- **Tempo de resolução:** intervalo entre abertura válida e resolução.
- **Backlog:** chamados ainda não resolvidos nem cancelados.
