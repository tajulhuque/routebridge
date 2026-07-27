# Architecture overview

RouteBridge uses a pragmatic layered monolith. Layers describe dependency direction and responsibility, not separate deployable services.

```text
Vue Web -> HTTP API -> Application -> Domain
                    \-> Infrastructure -> Application + Domain
```

## Responsibilities

- **Domain** owns entities, enums, value objects, invariants, and legal state transitions. It has no EF Core or web dependency.
- **Application** coordinates use cases and transactions, exposes DTOs, validates request-level concerns, and defines persistence and document-storage interfaces.
- **Infrastructure** implements those interfaces with EF Core, SQL Server, and local file storage. It contains mappings, migrations, and seed data.
- **API** is the composition root and HTTP boundary. Controllers translate use-case outcomes into status codes and consistent problem details.
- **Web** is a Vue SPA. Pinia holds shared client state only where it clarifies workflows; route-level views own local form state.

## Dependency rule

Dependencies point inward. Domain does not know about application or infrastructure. Application knows domain but not EF Core. Infrastructure knows application abstractions. API composes concrete services. The browser communicates only through documented HTTP endpoints.

## Intended request flow

Controllers accept request DTOs, call one application use case, and return response DTOs. Application handlers load aggregates through focused interfaces, invoke domain behavior, persist once, and return typed outcomes. Expected rule failures become RFC 9457-style validation problem details; unexpected failures remain server errors with trace identifiers.

## Data and concurrency

SQL Server is authoritative. Windows development defaults to persistent SQL Server Express LocalDB; `appsettings.Docker.json` and `scripts/start-docker.ps1` provide the same EF Core model and migrations against containerized SQL Server 2025. Connection-string configuration can target another SQL Server without code changes. EF Core mappings keep domain behavior independent of the hosting choice. Shipment is the main consistency boundary; stops, assignments, documents, and charges are modified in the context of a shipment workflow. A SQL Server `rowversion` on Shipment will protect high-contention workflow changes without adding concurrency machinery to every table.

All persisted timestamps are UTC. Monetary columns use explicit decimal precision. Reference numbers and motor-carrier numbers have unique indexes. Queries that display lists use projections and no-tracking reads.
