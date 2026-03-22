# FinanceDash

![Angular](https://img.shields.io/badge/Angular-19-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-9-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?style=for-the-badge&logo=chartdotjs&logoColor=white)

---

## Sobre o Projeto

**FinanceDash** e um dashboard financeiro completo para controle de receitas e despesas pessoais. A aplicacao permite visualizar resumos financeiros, graficos de evolucao mensal, distribuicao de gastos por categoria e gerenciamento completo de transacoes e categorias com autenticacao segura via JWT.

---

## Funcionalidades

- **Autenticacao completa** - Login, registro, refresh token e logout com JWT
- **Dashboard interativo** - KPIs de receitas, despesas, lucro liquido e total de transacoes
- **Grafico de linha** - Evolucao mensal de receitas e despesas (Chart.js)
- **Grafico de rosca** - Distribuicao de despesas por categoria
- **CRUD de Transacoes** - Criar, editar, excluir e listar transacoes com paginacao
- **CRUD de Categorias** - Gerenciamento completo de categorias com cor e icone
- **Filtros avancados** - Filtragem por mes, ano, tipo e categoria
- **Tema escuro** - Alternancia entre modo claro e escuro
- **Responsivo** - Layout adaptavel para desktop, tablet e mobile
- **Docker** - Deploy simplificado com Docker Compose

---

## Stack Tecnologica

| Camada       | Tecnologia                          |
|--------------|-------------------------------------|
| Frontend     | Angular 19, Angular Material, Chart.js |
| Backend      | .NET 9, ASP.NET Core Web API       |
| Banco de Dados | SQLite                            |
| ORM          | Entity Framework Core + Dapper      |
| Autenticacao | JWT (Access Token + Refresh Token)  |
| Containerizacao | Docker + Docker Compose          |
| Arquitetura  | Clean Architecture                  |

---

## Arquitetura

```
FinanceDash/
|
|-- FinanceDash.API/              # Camada de apresentacao (Controllers, Middlewares)
|   |-- Controllers/              # Endpoints REST
|   |-- Extensions/               # Registro de servicos (DI)
|   |-- Middlewares/              # Tratamento global de erros
|
|-- FinanceDash.Application/      # Camada de aplicacao (Use Cases, InputModels)
|   |-- InputModels/              # DTOs de entrada com validacao
|   |-- ViewModels/               # DTOs de saida
|   |-- Interfaces/UseCases/      # Contratos dos casos de uso
|   |-- UseCases/                 # Implementacoes dos casos de uso
|   |-- Services/                 # Servicos de aplicacao (Token, Auth)
|
|-- FinanceDash.Core/             # Camada de dominio (Entidades, Interfaces)
|   |-- Entities/                 # Entidades de dominio
|   |-- Enums/                    # Enumeracoes
|   |-- Exceptions/               # Excecoes de dominio
|   |-- Interfaces/               # Contratos de repositorios e operacoes
|
|-- FinanceDash.Infrastructure/   # Camada de infraestrutura (Banco, Repositorios)
|   |-- Database/
|       |-- Context/              # DbContext (EF Core)
|       |-- Repositories/         # Repositorios (EF Core - escrita)
|       |-- Operations/           # Operacoes (Dapper - leitura)
|       |-- UnitOfWork/           # Unit of Work
|
|-- client/                       # Frontend Angular
|   |-- src/app/
|       |-- core/                 # Services, guards, interceptors, models
|       |-- features/             # Componentes de pagina (Dashboard, Categories)
|       |-- shared/               # Componentes reutilizaveis
```

---

## Como Executar

### Pre-requisitos

- .NET 9 SDK
- Node.js 20+
- Angular CLI (`npm install -g @angular/cli`)

### Execucao Local

**Backend:**
```bash
cd FinanceDash.API
dotnet run
```
A API estara disponivel em `http://localhost:5013`.

**Frontend:**
```bash
cd client
npm install
ng serve
```
O frontend estara disponivel em `http://localhost:4200`.

### Execucao com Docker

```bash
docker-compose up --build
```

| Servico   | URL                       |
|-----------|---------------------------|
| Frontend  | http://localhost:4200      |
| Backend   | http://localhost:5013      |

---

## Credenciais de Demonstracao

| Campo  | Valor                  |
|--------|------------------------|
| Email  | demo@financedash.com   |
| Senha  | Demo@123               |

---

## Endpoints da API

### Autenticacao

| Metodo | Rota                  | Descricao              | Auth |
|--------|-----------------------|------------------------|------|
| POST   | `/api/auth/login`     | Realizar login         | Nao  |
| POST   | `/api/auth/register`  | Registrar usuario      | Nao  |
| POST   | `/api/auth/refresh`   | Renovar access token   | Nao  |
| POST   | `/api/auth/logout`    | Realizar logout        | Sim  |
| GET    | `/api/auth/me`        | Dados do usuario logado| Sim  |

### Dashboard

| Metodo | Rota                          | Descricao                | Auth |
|--------|-------------------------------|--------------------------|------|
| GET    | `/api/dashboard/summary`      | Resumo financeiro do mes | Sim  |
| GET    | `/api/dashboard/monthly-chart`| Dados do grafico mensal  | Sim  |

### Transacoes

| Metodo | Rota                     | Descricao                  | Auth |
|--------|--------------------------|----------------------------|------|
| GET    | `/api/transactions`      | Listar transacoes (paginado)| Sim  |
| POST   | `/api/transactions`      | Criar transacao            | Sim  |
| PUT    | `/api/transactions/:id`  | Atualizar transacao        | Sim  |
| DELETE | `/api/transactions/:id`  | Excluir transacao          | Sim  |

### Categorias

| Metodo | Rota                    | Descricao              | Auth |
|--------|-------------------------|------------------------|------|
| GET    | `/api/categories`       | Listar categorias      | Sim  |
| POST   | `/api/categories`       | Criar categoria        | Sim  |
| PUT    | `/api/categories/:id`   | Atualizar categoria    | Sim  |
| DELETE | `/api/categories/:id`   | Excluir categoria      | Sim  |

---

## Autor

**Vitor Nunes**

[![LinkedIn](https://img.shields.io/badge/LinkedIn-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/vitor-nunes-480442135)

---

> Desenvolvido com Angular, .NET e muito cafe.
