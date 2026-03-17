# Finance Dashboard — Angular 17 + .NET 8

![Angular](https://img.shields.io/badge/Angular-17-DD0031?logo=angular) ![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet) ![Chart.js](https://img.shields.io/badge/Chart.js-FF6384?logo=chartdotjs) ![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver)

A financial dashboard with real-time analytics, interactive charts, and transaction management.

## Features

- **KPI Cards** — income, expenses, net profit with month-over-month comparison
- **Line Chart** — monthly income vs expenses vs profit (12 months)
- **Donut Chart** — expenses breakdown by category (colors from database)
- **Transaction Table** — paginated, filterable, with inline delete
- **New Transaction Dialog** — category picker, date picker, type selector
- **Currency Formatting** — custom BRL pipe (R$ 1.234,56)

## Tech Stack

| Layer | Technology |
|-------|-----------|
| **Frontend** | Angular 17 (standalone) + Angular Material + Chart.js |
| **Backend** | .NET 8 Web API + Clean Architecture |
| **ORM/Query** | EF Core (write) + Dapper (read) |
| **Database** | SQL Server |

## Architecture

Clean Architecture — UseCase per operation, Repository (EF Core) for writes, Operation (Dapper) for complex reads with SQL JOINs, CASE WHEN, GROUP BY, LEFT JOIN VALUES(1..12).

## Getting Started

```bash
# Backend
cd FinanceDash
dotnet run --project FinanceDash.API
# API runs at http://localhost:5013

# Frontend
cd FinanceDash/client
npm install
ng serve
# App runs at http://localhost:4200
```

> Requires SQL Server. Seed: 8 categories + 120 transactions (6 past + 2 future months).

## API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/dashboard/summary?month=X&year=Y` | KPI summary |
| GET | `/api/dashboard/monthly-chart?year=Y` | 12-month data |
| GET | `/api/transactions?page=&pageSize=&month=&year=&type=&categoryId=` | Paginated list |
| POST | `/api/transactions` | Create transaction |
| DELETE | `/api/transactions/{id}` | Soft delete |
| GET | `/api/categories` | List categories |

## Author

**Vitor Nunes** — Fullstack Developer
[LinkedIn](https://linkedin.com/in/vitor-nunes-480442135)
