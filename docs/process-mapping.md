# Mapeamento de processos operacionais

## Objetivo
Padronizar o ciclo de atendimento de infraestrutura em uma rede de ensino, da identificação da necessidade até a validação do serviço executado. O fluxo abaixo é uma proposta de referência para configuração com cada rede; não representa um processo institucional já implantado.

## Macroprocessos

| Macroprocesso | Entrada | Atividade principal | Saída | Indicador |
|---|---|---|---|---|
| Gestão de unidades | Cadastro/alteração da escola | Manter identificação, localização e situação | Unidade ativa e identificável | Unidades ativas |
| Gestão de ativos | Aquisição, inspeção ou baixa | Registrar patrimônio, categoria, local e condição | Inventário atualizado | Ativos por condição |
| Solicitação | Necessidade identificada | Registrar unidade, categoria, descrição e prioridade | Ordem de serviço aberta | Chamados abertos |
| Triagem | Ordem aberta | Validar dados, classificar risco e definir responsável | Chamado priorizado | Tempo até triagem |
| Execução | Chamado atribuído | Diagnosticar, executar e atualizar andamento | Serviço executado | Tempo de atendimento |
| Encerramento | Serviço concluído | Registrar resolução e validar com solicitante | Chamado resolvido | Taxa de resolução |
| Gestão da rede | Dados consolidados | Analisar volume, criticidade e atrasos por unidade | Plano de ação gerencial | Backlog e vencidos |

## Fluxo ponta a ponta

1. Solicitante identifica uma necessidade de manutenção ou infraestrutura.
2. Registra a solicitação vinculando a unidade e, quando aplicável, o ativo.
3. A plataforma valida se a unidade está ativa e se o ativo pertence à unidade.
4. A equipe de operação realiza a triagem, classifica prioridade e atribui responsável.
5. O responsável atualiza o chamado durante a execução.
6. Após a conclusão, o chamado é marcado como resolvido.
7. A gestão acompanha indicadores por unidade e por rede.

```mermaid
flowchart TD
  A[Identificar necessidade] --> B[Registrar solicitação]
  B --> C{Unidade ativa?}
  C -- Não --> D[Corrigir cadastro]
  D --> B
  C -- Sim --> E[Triagem operacional]
  E --> F[Classificar prioridade e atribuir]
  F --> G[Executar atendimento]
  G --> H{Serviço concluído?}
  H -- Não --> G
  H -- Sim --> I[Registrar resolução]
  I --> J[Atualizar indicadores]
```

## Papéis e responsabilidades

| Papel | Responsabilidades | Permissões previstas |
|---|---|---|
| Administrador da rede | Governança, cadastros e visão consolidada | Administração global |
| Gestor operacional | Cadastro operacional, triagem e acompanhamento | Gestão de unidades e ativos |
| Operador | Abrir solicitações e acompanhar atendimento | Operação conforme vínculo |

A implementação atual contempla os perfis `Admin`, `Manager` e `Operator`. O escopo por unidade para usuários e gestores deve ser aplicado antes de uso multi-tenant em produção; autenticação por papel, isoladamente, não equivale a isolamento de dados por unidade.

## Estados da ordem de serviço

| Estado | Significado |
|---|---|
| `Open` | Solicitação registrada e aguardando triagem |
| `InProgress` | Atendimento em execução |
| `Waiting` | Aguardando insumo, fornecedor ou informação |
| `Resolved` | Serviço concluído |
| `Cancelled` | Solicitação cancelada com justificativa a registrar |

## Regras operacionais a formalizar com a rede
- Critérios de prioridade e impacto pedagógico/operacional.
- Horário útil, feriados e calendário de cada unidade.
- SLA por categoria e prioridade.
- Quem pode reabrir um chamado e em qual prazo.
- Evidências obrigatórias para encerramento.
- Critérios de escalonamento e comunicação à direção.
- Política de retenção e acesso aos registros.

## Indicadores recomendados
- Backlog: ordens não resolvidas nem canceladas.
- Vencidos: ordens abertas com prazo anterior ao instante atual.
- Tempo de primeira resposta: criação até primeira triagem.
- Tempo de resolução: criação até resolução.
- Cumprimento de SLA: ordens resolvidas dentro do prazo / ordens resolvidas elegíveis.
- Recorrência: chamados repetidos por ativo, categoria ou unidade.

> Os indicadores de primeira resposta, resolução e cumprimento de SLA exigem histórico de eventos e regras de calendário. A versão atual oferece visão inicial de backlog, criticidade, vencidos e distribuição por status/unidade.
