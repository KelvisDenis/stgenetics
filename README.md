# Good Hamburger

Desafio implementado com API REST em ASP.NET Core, frontend em Blazor e empacotamento com Docker Compose.

## Stack

- Backend: .NET 8 / ASP.NET Core Web API
- Frontend: Blazor Web App
- Arquitetura: DDD em camadas `Domain`, `Application`, `Infra`, `API`
- Persistencia: repositórios em memória com seed de cardápio
- Testes: xUnit para regras de desconto
- Documentação: Swagger habilitado na API

## Estrutura

```text
.
|-- back-end
|   |-- GoodHamburger.sln
|   |-- src
|   |   |-- GoodHamburger.Domain
|   |   |-- GoodHamburger.Application
|   |   |-- GoodHamburger.Infra
|   |   `-- GoodHamburger.API
|   `-- tests
|       `-- GoodHamburger.Tests
|-- front-end
|   `-- GoodHamburger.Front
`-- docker-compose.yml
```

## Arquitetura e decisoes

### Domain

- Entidades de cardápio e pedido
- Contratos de repositório
- Exceções de domínio
- Resposta de cálculo de preços

### Application

- DTOs de entrada e saída
- Mapeadores
- Serviços de aplicação
- Regra de precificação centralizada em `OrderPricingService`

### Infra

- Repositórios em memória
- Seed do cardápio com IDs estáveis
- Registro de dependências

### API

- Controllers REST
- Middleware global para respostas de erro `400`, `404` e `500`
- Swagger configurado

## Regras de negócio

- Um pedido pode ter no máximo:
  - 1 sanduíche
  - 1 acompanhamento
  - 1 bebida
- Duplicidade na mesma categoria retorna `400 Bad Request`
- Descontos:
  - combo completo (`sanduíche + acompanhamento + bebida`): `20%`
  - `sanduíche + bebida`: `15%`
  - `sanduíche + acompanhamento`: `10%`
- A API calcula:
  - `subtotal`
  - `discount`
  - `total`

## Seed do cardápio

Itens disponíveis:

- X-Burger
- X-Egg
- Fries
- Nuggets
- Soft Drink
- Juice

## Endpoints da API

Base URL da API: `http://localhost:8080`

### Cardápio

- `GET /api/menu`

### Pedidos

- `GET /api/orders`
- `GET /api/orders/{id}`
- `POST /api/orders`
- `PUT /api/orders/{id}`
- `DELETE /api/orders/{id}`

### Exemplo de criação

```json
{
  "customerName": "Maria",
  "menuItemIds": [
    "11111111-1111-1111-1111-111111111111",
    "33333333-3333-3333-3333-333333333333",
    "55555555-5555-5555-5555-555555555555"
  ]
}
```

## Frontend Blazor

Base URL do frontend: `http://localhost:8081`

Telas implementadas:

- Dashboard com listagem de pedidos
- Cardápio agrupado por categoria
- Criação de pedidos
- Edição e exclusão de pedidos

## Como rodar com Docker

Pré-requisito: Docker Desktop com `docker compose`.

Na raiz do projeto:

```bash
docker-compose up --build
```

Acesse:

- Frontend: `http://localhost:8081`
- Swagger da API: `http://localhost:8080/swagger`

## Como rodar sem Docker

### Backend

```bash
cd back-end
dotnet restore
dotnet run --project src/GoodHamburger.API
```

### Frontend

```bash
cd front-end
dotnet restore
dotnet run --project GoodHamburger.Front
```

## Testes

```bash
cd back-end
dotnet test
```

Cobertura principal:

- desconto de 20% no combo completo
- desconto de 15% em sanduíche + bebida
- desconto de 10% em sanduíche + acompanhamento
- cenário sem desconto
- bloqueio de itens duplicados por categoria

## Observações

- A persistência foi mantida em memória para cumprir o requisito de rodar sem dependências externas.