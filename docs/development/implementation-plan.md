# RouteBridge implementation plan

This checklist is the delivery record. Update it when a phase starts or finishes, including verification notes and any deliberate scope changes.

## Phase 1 — Repository and solution setup

- [x] Inspect the workspace and local toolchain.
- [x] Establish the .NET 10/C# 14 solution and layered project references.
- [x] Establish the Vue 3/TypeScript/Vite and Playwright skeletons.
- [x] Add SQL Server 2025 Docker Compose configuration.
- [x] Document architecture, domain language, assumptions, and agent workflow.
- [ ] Restore and compile backend projects (blocked: .NET 10 SDK not installed).
- [x] Install frontend dependencies and run build/type-check.

Exit criteria: structure is coherent, dependencies restore, empty shells build, and documentation can guide phase 2.

## Phase 2 — Domain model and business rules

- [ ] Implement entities, enums, domain errors, and explicit state transitions.
- [ ] Enforce financial, schedule, eligibility, sequencing, delivery, and invoicing invariants.
- [ ] Add focused xUnit domain tests for every initial rule.
- [ ] Build and run domain tests.

## Phase 3 — Database and seed data

- [ ] Implement `RouteBridgeDbContext`, configurations, indexes, decimal precision, and shipment rowversion.
- [ ] Add repository/unit-of-work interfaces only where use cases need them.
- [ ] Add initial migration and deterministic development scenarios.
- [ ] Add SQL Server container integration-test fixture.
- [ ] Apply migration, inspect data, and run persistence tests.

## Phase 4 — Core shipment APIs

- [ ] Add consistent problem-details middleware and API conventions.
- [ ] Add customers, carriers, shipments, stops, charges, and dashboard queries.
- [ ] Add create/update/status-action endpoints and OpenAPI descriptions.
- [ ] Add integration tests for valid and invalid workflows.

## Phase 5 — Vue application shell

- [ ] Establish product visual system, responsive navigation, API client, router, and shared states.
- [ ] Implement dashboard cards and application-level loading/error handling.
- [ ] Add component tests and verify a production build.

## Phase 6 — Shipment creation and listing

- [ ] Implement filter/search/pagination shipment table and status badges.
- [ ] Implement shipment form with ordered pickup/delivery stops and inline validation.
- [ ] Support Draft and ReadyForAssignment creation paths.
- [ ] Add frontend, API, and browser coverage.

## Phase 7 — Carrier assignment

- [ ] Implement eligibility query with explainable reasons.
- [ ] Implement tender, accept, reject, and cancel workflows.
- [ ] Add assignment UI and focused behavior/integration tests.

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
