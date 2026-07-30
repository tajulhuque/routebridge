# RouteBridge app use cases

RouteBridge helps a freight broker plan and manage truckload shipments.

## 1. Check the operation

Open the dashboard to see how many shipments exist and how many are:

- ready for a carrier;
- delivered but missing proof of delivery;
- ready to invoice.

## 2. Create a shipment

Choose a customer, equipment type, customer charge, and carrier pay.
Add the pickup and delivery stops in time order.

Save it as:

- **Draft** when the plan still needs work; or
- **Ready for assignment** when it has a valid pickup and delivery plan.

## 3. Finish a draft plan

While a shipment is still Draft, add or remove stops. Stops must remain in
schedule order. Once the shipment is ready for assignment, its stop plan is
locked.

## 4. Add shipment charges

Add extra charges such as lumper, detention, or layover. Customer and carrier
amounts are recorded separately because the broker may bill and pay different
amounts.

## 5. Cancel a shipment

Cancel a shipment that will no longer move. Delivered, invoiced, or already
cancelled shipments cannot be cancelled.

## Later workflow phases

The domain rules already describe carrier tendering, stop arrival and
completion, delivery, proof of delivery, and invoicing. Their API and user
interface workflows will be added in later phases.

## Demo data

The in-memory demo starts with:

- one customer;
- one eligible carrier and one ineligible carrier;
- one draft shipment;
- one shipment ready for assignment.

Demo changes disappear when the API restarts. SQL Server remains the supported
persistent database.
