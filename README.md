# RouteBridge

RouteBridge is a compact, realistic transportation management application for a domestic truckload freight brokerage. It is also a teaching project for practical coding-agent workflows: domain investigation, vertical-slice delivery, SQL diagnosis, tests, browser automation, and reusable agent guidance.

The first implementation is intentionally limited to shipment planning, carrier assignment, stop execution, documents, charges, and basic invoicing eligibility. It excludes GPS/telematics, EDI, external accounting, customs, route optimization, payment processing, production authentication, and cloud infrastructure.

## Technology

- .NET 10, ASP.NET Core 10, C# 14
- Entity Framework Core 10 with SQL Server 2022 LocalDB or containerized SQL Server 2025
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
- SQL Server 2022 Express LocalDB
- Optional: Docker Desktop with Compose for SQL Server 2025
- Optional: SQL Server tooling such as Azure Data Studio or `sqlcmd`

LocalDB is the lightweight Windows default. Docker remains a first-class optional profile for machines with enough memory.

## Local setup

For instructional work, start the database-free demo profile:

```powershell
.\scripts\start-demo.ps1
```

The demo uses an EF Core in-memory database, loads deterministic sample data, and
resets whenever the API process restarts. It is not a substitute for SQL Server
persistence testing.

To use persistent LocalDB instead, restore tools, create the LocalDB instance
once, and apply migrations:

```powershell
dotnet restore
sqllocaldb create RouteBridge
sqllocaldb start RouteBridge
dotnet tool restore
dotnet ef database update --project src/RouteBridge.Infrastructure --startup-project src/RouteBridge.Api
```

Start the LocalDB-backed application:

```powershell
.\scripts\start-local.ps1
```

The web app runs at `http://localhost:5173`; Swagger runs at `http://localhost:5042/swagger`.

### SQL Server 2025 container profile

On a machine with sufficient memory, start the same application and migrations against SQL Server 2025:

```powershell
.\scripts\start-docker.ps1
```

The `Docker` ASP.NET Core environment loads `appsettings.Docker.json`. You can also select any SQL Server without changing code:

```powershell
$env:ConnectionStrings__RouteBridge = '<SQL Server connection string>'
dotnet run --project src/RouteBridge.Api
```

The Docker SQL password is intentionally local-only. Do not reuse it outside local development.

## Database and seed data

EF Core migrations live under `src/RouteBridge.Infrastructure/Persistence/Migrations` and work across both SQL Server profiles. LocalDB data persists under the Windows user's profile. The local and Docker startup scripts apply deterministic development seed data after migrations.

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

API smoke tests do not require a database. Persistence integration tests create and remove a uniquely named LocalDB database; the optional container profile remains available for development. E2E tests start the API and web development servers.

## Troubleshooting

- `dotnet` not found: install the .NET 10 SDK and open a new terminal.
- LocalDB startup failures: run `sqllocaldb info RouteBridge`; logs live under `%LOCALAPPDATA%\Microsoft\Microsoft SQL Server Local DB\Instances\RouteBridge`.
- Docker SQL login failures: wait for `docker compose ps` to report the database healthy and verify port 1433 is free.
- Certificate warnings: trust the ASP.NET development certificate with `dotnet dev-certs https --trust`.
- PowerShell blocks `npm.ps1`: use `npm.cmd` or adjust the execution policy according to your organization’s policy.
- Stale schema: run the migration update command; do not edit tables manually.
- Docker startup failures: confirm Docker Desktop is running and enough memory is available, or use the LocalDB profile.

See [implementation-plan.md](docs/development/implementation-plan.md) for current progress.
