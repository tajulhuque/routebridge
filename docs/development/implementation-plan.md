# RouteBridge implementation plan

This checklist is the delivery record. Update it when a phase starts or finishes, including verification notes and any deliberate scope changes.

## Phase 1 — Repository and solution setup

- [x] Inspect the workspace and local toolchain.
- [x] Establish the .NET 10/C# 14 solution and layered project references.
- [x] Establish the Vue 3/TypeScript/Vite and Playwright skeletons.
- [x] Add SQL Server 2025 Docker Compose configuration.
- [x] Document architecture, domain language, assumptions, and agent workflow.
- [x] Restore and compile backend projects.
- [x] Install frontend dependencies and run build/type-check.

Exit criteria: structure is coherent, dependencies restore, empty shells build, and documentation can guide phase 2.

## Phase 2 — Domain model and business rules

- [x] Implement entities, enums, domain errors, and explicit state transitions.
- [x] Enforce financial, schedule, eligibility, sequencing, delivery, and invoicing invariants.
- [x] Add focused xUnit domain tests for every initial rule.
- [x] Build and run domain tests.

## Phase 3 — Database and seed data

- [x] Implement `RouteBridgeDbContext`, configurations, indexes, decimal precision, and shipment rowversion.
- [x] Add repository/unit-of-work interfaces only where use cases need them.
- [x] Add initial migration and deterministic development scenarios.
- [x] Add a disposable SQL Server LocalDB integration-test fixture while retaining the container profile.
- [x] Apply migration, inspect data, and run persistence tests.

## Phase 4 — Core shipment APIs

- [x] Add consistent problem-details middleware and API conventions.
- [x] Add customers, carriers, shipments, stops, charges, and dashboard queries.
- [x] Add create/update/status-action endpoints and OpenAPI descriptions.
- [x] Add integration tests for valid and invalid workflows.

## Phase 5 — Vue application shell

- [x] Establish product visual system, responsive navigation, API client, router, and shared states.
- [x] Implement dashboard cards and application-level loading/error handling.
- [x] Add component tests and verify a production build.

## Phase 6 — Shipment creation and listing

- [x] Implement filter/search/pagination shipment table and status badges.
- [x] Implement shipment form with ordered pickup/delivery stops and inline validation.
- [x] Support Draft and ReadyForAssignment creation paths.
- [x] Add frontend, API, and browser coverage.

## Phase 7 — Carrier assignment

- [x] Implement eligibility query with explainable reasons.
- [x] Implement tender, accept, reject, and cancel workflows.
- [x] Add assignment UI and focused behavior/integration tests.

## Phase 8 — Shipment execution

- [ ] Implement arrival, departure, ordered completion, InTransit, and Delivered actions.
- [ ] Implement activity history and shipment-detail execution UI.
- [ ] Add sequencing, concurrency, and end-to-end coverage.

## Phase 9 — Documents and invoicing

- [ ] Implement local document storage adapter and metadata endpoints.
- [ ] Implement proof-of-delivery promotion and invoice creation.
- [ ] Add charges UI, document UI, and invoicing workflow.
- [ ] Add the completion/POD/readiness Playwright flow.

## Phase 10 — Automated tests and documentation

- [ ] Complete backend, frontend, integration, and two required Playwright flows.
- [ ] Review Swagger, seed determinism, migration reproducibility, and error consistency.
- [ ] Verify all documented commands from a clean environment.
- [ ] Update domain and development documentation to match implemented behavior.

## Verification log

| Date | Phase | Result |
|---|---|---|
| 2026-07-26 | 1 | Workspace empty; Node 24.17.0, npm 11.13.0, Docker 29.1.3 and Compose 5.0 available. .NET SDK unavailable. Vue type-check and production build pass; Compose configuration validates. Backend restore/build pending. |
| 2026-07-26 | Runnable baseline | Installed .NET SDK 10.0.302; backend and frontend builds pass; 2 API and 2 Vue smoke tests pass. Added EF Core 10.0.10 context and initial migration, OpenAPI/Swagger, health endpoints, API-connected Vue shell, and LocalDB/Docker startup profiles. LocalDB runtime verification requires a pending Windows restart. |
| 2026-07-26 | 2 | Added the Shipment aggregate, carrier eligibility, assignments, ordered stop execution, charges, documents, POD promotion, and invoicing rules. Solution build passes with zero warnings; 18 domain, 2 API integration, and 2 Vue tests pass; frontend production build passes. The empty Application test project has no discoverable tests and times out only when included in the solution-wide test command. |
| 2026-07-27 | 3 | Mapped customers, carriers, shipments, stops, assignments, charges, documents, and invoice state to SQL Server. Added unique business indexes, decimal precision, UTC materialization, shipment rowversion, focused repositories/unit of work, a reviewed migration, stable development scenarios, and disposable LocalDB tests. Solution build passes with zero warnings; 18 domain tests and 5 integration tests pass. |
| 2026-07-30 | 4 | Added application operations, REST queries and shipment commands, consistent business-rule problem details, OpenAPI response metadata, and an explicit in-memory demo profile with deterministic seed data. SQL Server and its migrations remain authoritative. Solution build and 7 database-independent API tests pass; SQL-backed persistence tests remain blocked by the damaged machine-level LocalDB instance. |
| 2026-07-30 | 5 | Replaced the setup placeholder with an operations-focused Vue shell, responsive navigation, shared API client and Pinia dashboard state, live shipment metrics, recent-load and next-action panels, retry/loading/empty states, and honest placeholders for later workflows. Three component tests and the frontend production build pass. |
| 2026-08-02 | 6 | Added shipment search, status filtering, pagination, status presentation, and a two-path shipment form with ordered stops and inline validation. Added API, component, and Playwright coverage for shipment creation and listing. |
| 2026-08-02 | 7 | Added shipment-scoped carrier eligibility with stable reason codes, tender/accept/reject/cancel endpoints, assignment history in shipment detail, and a responsive carrier desk for ready and assigned loads. Three focused API integration tests and one component test pass; the solution and frontend production builds pass with zero warnings. Added a Playwright carrier-assignment flow. |
