# Carrier eligibility

Carrier assignment answers two questions: is this carrier legally and operationally eligible, and has the carrier accepted the brokerage’s tender?

A carrier is eligible only when all three conditions hold at the time of tender:

1. The carrier account is active.
2. Insurance has not expired as of the supplied business date.
3. The carrier supports the shipment’s required equipment type.

Dry van, refrigerated, and flatbed capabilities are explicit. A refrigerated carrier is not assumed to accept dry-van work unless dry van is also listed.

The eligible-carrier query includes every candidate with stable reason codes such as `CarrierInactive`, `InsuranceExpired`, and `EquipmentNotSupported`. This lets operations staff understand and correct exceptions without duplicating the rule in the browser.

A tender starts as `Tendered`. Acceptance creates the shipment’s active assignment and allows the shipment to become `Assigned`. Rejection or cancellation closes that attempt. The initial system allows only one current, non-cancelled assignment per shipment; another carrier can be tendered after the prior attempt is closed.

