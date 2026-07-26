# RouteBridge Agent Guide

RouteBridge is a freight-brokerage TMS. Start investigations at `README.md`.

- Architecture guidance lives in `docs/architecture/`; business meaning and rules live in `docs/domain/`.
- Read the relevant domain documents before changing shipment, stop, assignment, document, charge, or invoice behavior.
- Investigate existing code, tests, migrations, and data flow before implementing.
- Preserve business rules across the domain, application, API, and UI layers. The UI may guide users, but server-side validation is authoritative.
- Add or update behavior-focused tests whenever behavior changes. Do not silently weaken domain validation to make a test pass.
- SQL Server is the supported database. Change schema through reviewed EF Core migrations, not ad hoc database edits.
- Run the narrowest relevant tests first, then broader suites when the focused tests pass.
- Keep timestamps in UTC and money as `decimal`; use asynchronous database and file operations.
- Keep the initial scope focused. Do not add integrations or infrastructure excluded by `README.md`.
- At handoff, report what changed, important decisions or assumptions, and exactly how the work was verified.

