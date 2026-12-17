# Decisões de arquitetura

## ADR-001 — API REST com ASP.NET Core
- **Status:** adotada para o MVP.
- **Contexto:** o sistema precisa atender aplicações web, mobile e integrações futuras.
- **Decisão:** expor recursos operacionais por API REST em ASP.NET Core 8.
- **Consequências:** contratos HTTP documentáveis via Swagger; autenticação stateless com JWT; validação de entrada e versionamento devem evoluir junto aos contratos.

## ADR-002 — PostgreSQL com Entity Framework Core
- **Status:** adotada para o MVP.
- **Contexto:** dados relacionais entre unidades, ativos, usuários e ordens de serviço.
- **Decisão:** persistência relacional com PostgreSQL e EF Core/Npgsql.
- **Consequências:** integridade referencial e índices no banco; migrações versionadas são necessárias para evolução segura do schema. O bootstrap atual usa `EnsureCreated` como conveniência de demonstração, não como estratégia recomendada de produção.

## ADR-003 — Autorização por papéis
- **Status:** adotada parcialmente.
- **Contexto:** diferentes perfis executam tarefas distintas.
- **Decisão:** JWT com papéis `Admin`, `Manager` e `Operator`.
- **Consequências:** papéis controlam capacidades gerais; a autorização por escopo de unidade ainda precisa ser implementada para impedir acesso cruzado entre unidades.

## ADR-004 — Docker Compose para ambiente local
- **Status:** adotada.
- **Contexto:** facilitar reprodução do ambiente por recrutadores e contribuidores.
- **Decisão:** API e PostgreSQL executados por Docker Compose.
- **Consequências:** ambiente local reproduzível; segredos de produção devem ser injetados por ambiente/secret manager, nunca mantidos no repositório.

## Evoluções arquiteturais prioritárias
1. Substituir `EnsureCreated` por migrações EF Core versionadas.
2. Implementar autorização por unidade e testes automatizados.
3. Adicionar trilha de auditoria para eventos operacionais.
4. Introduzir paginação, ordenação e filtros com limites.
5. Adicionar observabilidade estruturada, rate limiting e gestão segura de segredos.
