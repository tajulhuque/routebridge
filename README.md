# RouteBridge

RouteBridge is a compact, realistic transportation management application for a domestic truckload freight brokerage. It is also a teaching project for practical coding-agent workflows: domain investigation, vertical-slice delivery, SQL diagnosis, tests, browser automation, and reusable agent guidance.

The first implementation is intentionally limited to shipment planning, carrier assignment, stop execution, documents, charges, and basic invoicing eligibility. It excludes GPS/telematics, EDI, external accounting, customs, route optimization, payment processing, production authentication, and cloud infrastructure.

## Technology

- .NET 10, ASP.NET Core 10, C# 14
- Entity Framework Core 10 and SQL Server 2025
- Vue 3.5.40, TypeScript, Vite, Pinia, Vue Router
- xUnit v3, Vitest, Playwright
- Docker Compose and OpenAPI

Vue is pinned to the latest stable Vue 3 release verified when the skeleton was created. Upgrade it deliberately and run frontend tests rather than using an unbounded dependency.

## Repository layout

```text
src/
  RouteBridge.Api/             HTTP boundary and composition root
  RouteBridge.Application/     use cases, DTOs, validation, interfaces
  RouteBridge.Domain/          entities, enums, value objects, business rules
  RouteBridge.Infrastructure/  EF Core, SQL Server, local document storage
  RouteBridge.Web/             Vue application
tests/
  RouteBridge.Domain.Tests/
  RouteBridge.Application.Tests/
  RouteBridge.IntegrationTests/
  RouteBridge.E2E/
docs/
  architecture/
  domain/
  development/
scripts/
```

## Prerequisites

- .NET 10 SDK (`10.0.100` or a later compatible feature band)
- Node.js 22 or newer and npm
- Docker Desktop with Compose
- Optional: SQL Server tooling such as Azure Data Studio or `sqlcmd`

The current workstation has Node and Docker, but the .NET SDK was not available during initial scaffolding.

## Local setup

These commands describe the intended workflow once phase 2 and phase 3 are implemented:

```powershell
docker compose up -d sqlserver
dotnet restore
dotnet ef database update --project src/RouteBridge.Infrastructure --startup-project src/RouteBridge.Api
dotnet run --project src/RouteBridge.Api
```

In another terminal:

```powershell
cd src/RouteBridge.Web
npm install
npm run dev
```

The development SQL password is intentionally local-only and appears in both Compose and application settings. Do not reuse it outside local development.

## Database and seed data

EF Core migrations will live under `src/RouteBridge.Infrastructure/Persistence/Migrations`. The API startup project supplies configuration. Deterministic development seed data will be added in phase 3 and applied explicitly through the application startup seeder in Development.

Migration commands:

```powershell
dotnet tool restore
dotnet ef migrations add <MigrationName> --project src/RouteBridge.Infrastructure --startup-project src/RouteBridge.Api
dotnet ef database update --project src/RouteBridge.Infrastructure --startup-project src/RouteBridge.Api
```

## Tests

```powershell
dotnet test tests/RouteBridge.Domain.Tests
dotnet test tests/RouteBridge.Application.Tests
dotnet test tests/RouteBridge.IntegrationTests
dotnet test
```

```powershell
cd src/RouteBridge.Web
npm test
```

```powershell
cd tests/RouteBridge.E2E
npm install
npx playwright install
npm test
```

Integration tests will use a disposable SQL Server container and therefore require Docker. E2E tests will start the API and web development servers.

## Troubleshooting

- `dotnet` not found: install the .NET 10 SDK and open a new terminal.
- SQL login failures: wait for `docker compose ps` to report the database healthy and verify port 1433 is free.
- Certificate warnings: trust the ASP.NET development certificate with `dotnet dev-certs https --trust`.
- PowerShell blocks `npm.ps1`: use `npm.cmd` or adjust the execution policy according to your organization’s policy.
- Stale schema: run the migration update command; do not edit tables manually.
- Integration container startup failures: confirm Docker Desktop is running and enough memory is available.

See [implementation-plan.md](docs/development/implementation-plan.md) for current progress.

