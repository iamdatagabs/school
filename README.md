# SchoolOps — Plataforma de Gestão Operacional de Escolas

API de gestão operacional para redes de ensino com múltiplas unidades, construída com **C# 12, ASP.NET Core 8, Entity Framework Core 8 e PostgreSQL 16**.

## Problema de negócio
Solicitações de manutenção e infraestrutura distribuídas entre escolas ficam frequentemente dispersas em planilhas, e-mails e mensagens. O SchoolOps centraliza unidades, inventário de ativos e ordens de serviço, oferecendo rastreabilidade e indicadores para a gestão da rede.

## Funcionalidades
- Cadastro, consulta e ativação/desativação de unidades escolares.
- Inventário de infraestrutura por unidade, com categoria, localização e condição.
- Abertura e acompanhamento de chamados com prioridade, status, prazo e responsável.
- Dashboard consolidado: unidades, ativos, chamados abertos, criticidade, atrasos e distribuição por status/unidade.
- Autenticação JWT, senhas com BCrypt e autorização por perfil (Admin, Manager e Operator).
- Validação de vínculo entre chamado, ativo e unidade; índices de unicidade no PostgreSQL.
- Swagger e health check.

## Arquitetura
```
Cliente Web / Mobile / BI
        | HTTP + JWT
ASP.NET Core 8 Web API
  |-- AuthController
  |-- UnitsController
  |-- AssetsController
  |-- WorkOrdersController + Dashboard
        |
Entity Framework Core 8
        |
PostgreSQL 16
```

## Executar localmente
Requisitos: Docker e Docker Compose.
```bash
git clone https://github.com/iamdatagabs/school.git
cd school
docker compose up --build
```
- API: http://localhost:8080
- Swagger: http://localhost:8080/swagger
- Health: http://localhost:8080/health

Credencial local demonstrativa: `admin@schoolops.local` / `SchoolOps@2026`. **Troque a senha, a chave JWT e a senha do banco antes de qualquer implantação real.** O seed é apenas para desenvolvimento.

## Endpoints
| Verbo | Rota | Descrição |
|---|---|---|
| POST | /api/auth/login | Login e emissão de JWT |
| POST | /api/auth/register | Cadastro de operador |
| GET / POST | /api/units | Listar e cadastrar unidades |
| PATCH | /api/units/{id}/status | Ativar/desativar unidade |
| GET / POST | /api/assets | Consultar e cadastrar ativos |
| PATCH | /api/assets/{id}/condition | Atualizar condição do ativo |
| GET / POST | /api/work-orders | Consultar e abrir chamados |
| PATCH | /api/work-orders/{id} | Atualizar status/prioridade/atribuição |
| GET | /api/overview/dashboard | Indicadores consolidados |

As rotas de negócio exigem `Authorization: Bearer <token>`. O cadastro público cria somente perfil Operator. Cadastro de unidades e ativos exige Admin ou Manager.

## Processos e governança operacional
- [Mapeamento de processos](docs/process-mapping.md): fluxo ponta a ponta, papéis, estados e indicadores.
- [Matriz proposta de SLA](docs/sla-and-priorities.md): prioridades, metas e regras que dependem de validação da rede.
- [Decisões de arquitetura](docs/architecture-decisions.md): justificativas técnicas e limitações conhecidas.

## Cenário demonstrativo
O banco é inicializado com unidades e ativos fictícios para facilitar a exploração do fluxo. A referência a redes com 100+ unidades descreve o contexto de negócio pretendido; não representa teste de carga ou benchmark já executado nesta versão.

## Roadmap
- [x] API REST, domínio e persistência PostgreSQL.
- [x] Gestão de unidades, ativos e ordens de serviço.
- [x] Autenticação JWT e perfis.
- [x] Indicadores operacionais e Docker Compose.
- [ ] Migrações EF Core versionadas e testes automatizados.
- [ ] Paginação, auditoria e histórico de chamados.
- [ ] SLA configurável, notificações e anexos.
- [ ] Frontend web com gráficos e visão multiunidade.
- [ ] CI/CD, observabilidade, rate limiting e hardening de produção.

## Autor
**Gabriel Passos** · [GitHub](https://github.com/iamdatagabs)