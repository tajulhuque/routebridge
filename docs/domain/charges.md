# Charges

A shipment has negotiated base economics and optional additional items.

- `CustomerCharge` is the base amount billed to the customer.
- `CarrierPay` is the base amount owed to the carrier.
- `ShipmentCharge.CustomerAmount` is an additional customer-side component.
- `ShipmentCharge.CarrierAmount` is an additional carrier-side component.

Line haul is the normal base movement cost, but it remains an available charge type so imported or itemized commercial records can represent it consistently. Accessorial types include detention, lumper, layover, truck ordered not used, and other.

One event can affect the two sides differently. A $150 lumper receipt might be reimbursed fully by the customer and passed fully to the carrier; detention might be billed at $250 while paying the carrier $200; a customer-only adjustment has zero carrier amount.

All base and component amounts are nonnegative decimals. Corrections in the first version replace or remove an erroneous item rather than entering negative credits. Currency is assumed to be USD and is not stored per row.

