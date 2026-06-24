# OpsDesk

OpsDesk is a small internal operations platform built with ASP.NET Core, Angular, SQL Server, JWT authentication, role-based access, CRUD, filtering, validation, auditing, logging, Docker and Swagger.

## Screenshots

| Login | Dashboard |
| --- | --- |
| ![Login](docs/screenshots/login.png) | ![Dashboard](docs/screenshots/dashboard.png) |

| Ticket list with filters | Swagger |
| --- | --- |
| ![Tickets](docs/screenshots/tickets.png) | ![Swagger](docs/screenshots/swagger.png) |

> Placeholder image paths are included for README layout. Replace files under `docs/screenshots/` with real captures when available.

## Features

- JWT authentication with Admin and Agent roles
- Client and ticket CRUD with soft delete
- Pagination, search, filtering, and sorting
- Dashboard summary with ticket counts and recent activity
- Admin user management
- FluentValidation on create/update DTOs
- Global API error handling and structured error responses
- Serilog request logging
- EF Core migrations and SQL Server seed data
- Angular Material UI with route guards and HTTP interceptors
- Docker Compose for API + SQL Server
- GitHub Actions CI for backend and frontend builds

## Tech stack

**Backend:** ASP.NET Core 8, EF Core, SQL Server, FluentValidation, Serilog, JWT, BCrypt, Swagger

**Frontend:** Angular 19, standalone components, Angular Material, reactive forms, RxJS

**Tooling:** Docker, docker-compose, xUnit, GitHub Actions

## Architecture

```mermaid
flowchart TB
  subgraph Presentation
    API[OpsDesk.Api]
  end

  subgraph Application
    APP[OpsDesk.Application]
  end

  subgraph Domain
    DOM[OpsDesk.Domain]
  end

  subgraph Infrastructure
    INF[OpsDesk.Infrastructure]
  end

  API --> APP
  APP --> DOM
  INF --> DOM
  INF --> APP
  API --> INF
```

Layers:

- **Domain** — entities, enums, audit/soft-delete contracts
- **Application** — DTOs, services, validators, mapping
- **Infrastructure** — EF Core, repositories, JWT token service, migrations
- **Api** — controllers, middleware, auth, Swagger

API endpoints never expose EF entities directly.

## Run locally

### Prerequisites

- .NET 8 SDK
- Node.js 20+
- Docker (for SQL Server and optional API container)

### Option 1: Docker Compose (recommended)

From the repository root:

```bash
cd opsdesk-aspnetcore-angular
docker compose up --build
```

Services:

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- SQL Server: `localhost:1433`

Default seeded users:

| Email | Password | Role |
| --- | --- | --- |
| admin@opsdesk.local | Admin123! | Admin |
| agent@opsdesk.local | Agent123! | Agent |

Run the Angular client separately:

```bash
cd client
npm install
npm start
```

App: http://localhost:4200

### Option 2: Local development

1. Start SQL Server (Docker):

```bash
docker compose up sqlserver -d
```

2. Run the API:

```bash
cd server/OpsDesk.Api
dotnet run
```

3. Run the Angular app:

```bash
cd client
npm install
npm start
```

Environment variables (Docker API service):

- `ConnectionStrings__DefaultConnection`
- `Jwt__Issuer`, `Jwt__Audience`, `Jwt__Secret`, `Jwt__ExpirationMinutes`

## API docs / Swagger

With the API running in Development, open:

- http://localhost:5000/swagger

Authorize using `Bearer {token}` from `POST /api/auth/login`.

## Tests

```bash
cd server
dotnet test
```

Coverage includes auth service behavior, client service rules, ticket repository filtering, and FluentValidation rules.

## What this demonstrates

- Clean, pragmatic layered architecture for maintainable business software
- Secure API design with DTOs, validation, RBAC, and JWT
- Realistic CRUD workflows with pagination and filtering
- Cross-cutting concerns: logging, exception handling, auditing, soft delete
- Full-stack integration between ASP.NET Core and Angular
- Containerized SQL Server and CI-ready repository structure

## Future improvements

- Refresh tokens and password reset flow
- Audit log table for entity change history
- SignalR for live ticket updates
- Angular e2e tests (Playwright/Cypress)
- Production Helm/Kubernetes manifests
- Email notifications for ticket assignment
