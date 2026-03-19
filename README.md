# Agenda de Tarefas API

API RESTful para gerenciamento de tarefas com arquitetura em camadas, Entity Framework Core, validações robustas e ciclo completo Red-Green-Refactor.

## Visão geral

O projeto implementa um backend moderno para agendamento de tarefas com:

- CRUD completo de tarefas
- Alteração de status (concluir ou reabrir)
- Filtros por status, prioridade e data de vencimento
- Tratamento global de exceções com ProblemDetails
- Testes unitários e de integração

## Stack técnica

| Camada | Tecnologias |
|---|---|
| Runtime | .NET 10 / ASP.NET Core Web API |
| Persistência | Entity Framework Core 10 + SQLite |
| Testes unitários | xUnit + FluentAssertions + Moq |
| Testes de integração | xUnit + FluentAssertions + WebApplicationFactory |
| Validação | FluentValidation |
| Documentação | Swagger / Swashbuckle |
| Erros | IExceptionHandler + ProblemDetails |
| Injeção de dependência | DI nativa do ASP.NET Core |

Observação: a implementação está em .NET 10 por disponibilidade de SDK no ambiente, mantendo práticas compatíveis com .NET moderno (incluindo .NET 8).

## Arquitetura do projeto

```text
src/
├── AgendaTarefas.Domain/           # Entidades, Enums, Interfaces, Exceções
├── AgendaTarefas.Application/      # DTOs, Serviços, Validadores, Mappings
├── AgendaTarefas.Infrastructure/   # EF Core, DbContext, Repositório, Migrations
└── AgendaTarefas.Api/              # Controllers, Filters, Middleware, Program

tests/
├── AgendaTarefas.UnitTests/        # 29 testes (domínio + aplicação)
└── AgendaTarefas.IntegrationTests/ # 10 testes HTTP end-to-end
```

## Funcionalidades

- Criar tarefa
- Listar tarefas
- Buscar tarefa por id
- Atualizar tarefa
- Remover tarefa
- Marcar tarefa como concluída
- Reabrir tarefa como pendente
- Filtrar tarefas por situação, prioridade e data de vencimento

## Pré-requisitos

- SDK .NET 10 instalado
- Ferramenta EF Core CLI instalada:

```bash
dotnet tool install --global dotnet-ef
```

## Como executar

```bash
# 1) Restaurar pacotes
dotnet restore

# 2) Compilar
dotnet build

# 3) Executar API
dotnet run --project src/AgendaTarefas.Api --urls "http://127.0.0.1:5077"
```

Swagger:

- http://127.0.0.1:5077/swagger

## Banco de dados e migrações

Connection string padrão:

- Data Source=agenda_tarefas.db

Comandos úteis:

```bash
# Criar nova migration
dotnet ef migrations add NomeDaMigration \
	--project src/AgendaTarefas.Infrastructure \
	--startup-project src/AgendaTarefas.Api \
	--output-dir Data/Migrations

# Aplicar migrations
dotnet ef database update \
	--project src/AgendaTarefas.Infrastructure \
	--startup-project src/AgendaTarefas.Api
```

## Testes automatizados

```bash
# Todos os testes
dotnet test

# Apenas unitários
dotnet test tests/AgendaTarefas.UnitTests

# Apenas integração
dotnet test tests/AgendaTarefas.IntegrationTests
```

Resultado atual validado:

- 39 testes executados
- 39 aprovados
- 0 falhas

## Smoke test prático

Com a API em execução, rode os comandos abaixo para validar o fluxo principal:

```bash
# Criar
curl -X POST "http://127.0.0.1:5077/api/tarefas" \
	-H "Content-Type: application/json" \
	-d '{
		"titulo":"Teste prático API",
		"descricao":"Fluxo E2E manual",
		"dataVencimento":"2030-12-31T00:00:00Z",
		"prioridade":2
	}'

# Listar
curl "http://127.0.0.1:5077/api/tarefas"

# Filtrar por concluídas
curl "http://127.0.0.1:5077/api/tarefas/filtro?situacao=2"
```

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| GET | /api/tarefas | Lista todas as tarefas |
| GET | /api/tarefas/{id} | Busca tarefa por id |
| GET | /api/tarefas/filtro | Filtra por situação, prioridade ou data |
| POST | /api/tarefas | Cria nova tarefa |
| PUT | /api/tarefas/{id} | Atualiza tarefa |
| DELETE | /api/tarefas/{id} | Remove tarefa |
| PATCH | /api/tarefas/{id}/situacao?concluir=true ou false | Conclui ou reabre tarefa |

## Contratos principais

### Criar tarefa (POST /api/tarefas)

```json
{
	"titulo": "Implementar autenticação",
	"descricao": "Usar JWT Bearer",
	"dataVencimento": "2030-12-31T00:00:00Z",
	"prioridade": 2
}
```

### Resposta de tarefa

```json
{
	"id": 1,
	"titulo": "Implementar autenticação",
	"descricao": "Usar JWT Bearer",
	"dataCriacao": "2026-03-19T20:00:00Z",
	"dataVencimento": "2030-12-31T00:00:00Z",
	"dataConclusao": null,
	"situacao": 0,
	"prioridade": 2
}
```

## Mapeamento de enums

SituacaoTarefa:

- 0 = Pendente
- 1 = EmAndamento
- 2 = Concluida
- 3 = Cancelada

PrioridadeTarefa:

- 0 = Baixa
- 1 = Media
- 2 = Alta
- 3 = Critica

## Regras de negócio relevantes

- Título é obrigatório e limitado a 200 caracteres
- Data de vencimento não pode ser no passado
- Não é permitido editar tarefa concluída
- Não é permitido concluir tarefa cancelada
- Não é permitido cancelar tarefa concluída

## Tratamento de erros

Principais retornos:

- 400: dados inválidos de requisição
- 404: recurso não encontrado
- 409: operação de negócio não permitida
- 422: erro de validação de entrada
- 500: erro interno não tratado

## TDD aplicado

- Red: testes escritos primeiro para descrever o comportamento
- Green: implementação mínima para passar nos testes
- Refactor: melhorias de design sem quebrar o comportamento

## Melhorias futuras

- Autenticação e autorização (JWT)
- Paginação e ordenação avançada em listagens
- Observabilidade com OpenTelemetry
- Containerização com Docker e pipeline CI/CD
