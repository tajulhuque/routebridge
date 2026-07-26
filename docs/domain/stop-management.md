# Stop management

Stops are the executable plan for a load. Pickup stops release freight to the carrier; delivery stops transfer it to a consignee. Multi-stop loads may contain several of either.

Sequence numbers are one-based, contiguous, and unique within a shipment. A shipment can become ready for assignment only with at least one pickup and one delivery. Scheduled delivery occurs after scheduled pickup, and schedules should not move backward as sequence increases.

Each stop progresses from `Pending` to `Arrived` to `Completed`. Arrival records `ActualArrivalUtc`; departure/completion records `ActualDepartureUtc`. Cancellation is reserved for a stop removed from execution and does not let later required stops bypass ordering.

Required stops must complete in sequence. A user cannot complete stop 3 while stop 2 is pending or merely arrived. This invariant is checked against authoritative shipment data in one transaction. The first completed pickup is a prerequisite for `InTransit`; every required stop must be completed before `Delivered`.

Edits that reorder, add, or remove stops after assignment need explicit policy. The first version will prevent material plan changes once a carrier has accepted rather than attempting dispatch-change management.

