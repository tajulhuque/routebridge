# Freight brokerage glossary

- **Freight broker:** The intermediary that arranges transportation between a customer and a motor carrier. RouteBridge models the brokerage’s operational work; the broker does not own the truck.
- **Shipper:** The party or facility that releases freight at pickup. In casual speech this can also mean the paying customer, but RouteBridge keeps the customer account distinct from a stop facility.
- **Customer:** The company that hires the brokerage and receives the freight invoice.
- **Carrier:** The motor carrier that supplies the truck and driver and is paid by the brokerage.
- **Consignee:** The party or facility receiving freight at delivery.
- **Load / shipment:** The freight movement being brokered. RouteBridge uses `Shipment` as the system term.
- **Lane:** The origin-to-destination market pair, such as Atlanta, GA to Charlotte, NC.
- **Tender:** An offer of a shipment to a carrier. A tender becomes operationally binding when accepted.
- **Line haul:** The base transportation charge for moving the load, excluding accessorials.
- **Accessorial:** A charge for service or delay beyond normal line haul, such as detention, lumper, or layover.
- **Detention:** Compensation for excessive waiting time at a facility.
- **Lumper:** A third-party loading or unloading service, commonly used at warehouses.
- **Layover:** Compensation when a truck is delayed into another operating day.
- **Bill of lading (BOL):** The shipping document describing freight tendered to the carrier at pickup.
- **Proof of delivery (POD):** Evidence, usually a signed delivery document, that the consignee received the freight.
- **Dry van:** An enclosed, non-temperature-controlled trailer.
- **Refrigerated trailer / reefer:** An enclosed trailer capable of temperature control.
- **Flatbed:** An open deck trailer used for freight suited to side, crane, or overhead loading.

## Money terminology

The **customer charge** is revenue billed by the brokerage to its customer. **Carrier pay** is the amount the brokerage owes the carrier. They are independently negotiated amounts, not a single net value.

Additional `ShipmentCharge` records carry two separate components: `CustomerAmount` adds to what may be invoiced to the customer, while `CarrierAmount` adds to what may be paid to the carrier. Either side can be zero. The difference between total customer charges and total carrier costs is the brokerage’s gross margin before overhead; RouteBridge does not treat that difference as a charge.

