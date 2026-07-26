# Shipment lifecycle

A shipment begins as a customer request translated into operational details: equipment, freight, money, and an ordered plan of stops.

`Draft` is editable planning work. `ReadyForAssignment` means the plan has at least one pickup and one delivery and may be tendered. `Assigned` means a carrier tender has been accepted. `InTransit` means an accepted carrier has completed the first pickup and the broker has started execution. `Delivered` means all required stops are complete. `ReadyToInvoice` means delivered freight also has proof of delivery. `Invoiced` records that the customer invoice was created. `Cancelled` is terminal for the initial system.

Transitions are commands with prerequisites, not arbitrary status edits. The interface should offer only sensible actions, but the server rechecks every rule because requests may be stale, automated, or concurrent.

The lifecycle deliberately separates operational facts:

- Accepting a tender does not prove pickup.
- Completing pickup does not automatically claim the truck is in transit.
- Completing the final stop does not automatically mark the shipment delivered.
- Delivery does not establish billing readiness until proof of delivery is present.

This separation produces an explainable audit trail and useful exception queues on the dashboard.

