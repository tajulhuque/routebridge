# Initial decisions and assumptions

## Architectural decisions

1. **Layered monolith.** The domain is rich enough to teach boundaries and investigations, but not large enough to justify services or a message bus.
2. **Shipment as the workflow aggregate.** Stop order, assignment acceptance, delivery, and invoice readiness are cross-record invariants coordinated through shipment behavior and application use cases.
3. **Explicit transitions.** Shipment, stop, and assignment statuses change through named methods/use cases rather than public setters.
4. **Application validation plus domain invariants.** Input shape and lookup failures are handled in the application layer; rules that must always hold are enforced by domain behavior.
5. **REST controllers.** Feature-oriented folders may group DTOs and handlers, while controllers keep endpoint discovery familiar for course participants.
6. **Problem details.** Validation failures use a stable `errors` dictionary keyed by field or business-rule code.
7. **SQL Server test fidelity.** Windows development and integration tests use persistent or disposable SQL Server Express LocalDB databases rather than EF’s in-memory provider. A SQL Server 2025 Docker profile remains available for compatibility verification.
8. **Local document adapter.** Metadata is transactional in SQL; file bytes are stored behind `IDocumentStorage`. Failed uploads must be cleaned up or left traceable.
9. **No production authentication yet.** API and UI include obvious composition points for later identity work but no fake security model.
10. **Deterministic IDs in seed data.** Known GUIDs and fixed relative scenarios make documentation, SQL exercises, and automation stable.

## Domain assumptions

- Initial equipment types are `DryVan`, `Refrigerated`, and `Flatbed`.
- Insurance is eligible through its expiration calendar date in the brokerage’s operating convention; application code compares the supplied business date, not local server time.
- Only one non-cancelled assignment may be current for a shipment.
- Rejecting or cancelling a tender returns an otherwise valid shipment to `ReadyForAssignment`.
- Completing the first pickup does not by itself set `InTransit`; the transition is explicit and validates both pickup completion and accepted assignment.
- Completing all stops does not by itself set `Delivered`; the delivery transition is explicit and validated.
- Uploading proof of delivery to a delivered shipment promotes it to `ReadyToInvoice` in the same use case.
- Invoice amount is the customer charge plus customer-side shipment charges. Carrier pay and carrier-side charges are separate and do not reduce the customer invoice.
- Stops use contiguous, one-based sequence numbers within a shipment.
- Scheduled delivery must be after the earliest scheduled pickup. Multi-stop schedules must also be nondecreasing by sequence.

## Open implementation choices

- Final pagination defaults and maximum page size will be chosen with the shipment-list slice.
- File-size and allowed-content-type limits will be selected with the document slice.
- Whether activity history is append-only domain events or an explicit audit entity will be decided before shipment details; an explicit persisted activity record is currently favored for teaching SQL investigation.
