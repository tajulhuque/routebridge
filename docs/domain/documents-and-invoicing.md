# Documents and invoicing

Shipment documents provide operational evidence. RouteBridge recognizes bills of lading, proof of delivery, rate confirmations, and other documents. The database stores metadata and a storage key; file bytes are handled through a replaceable storage interface.

The bill of lading describes freight given to the carrier. A rate confirmation records commercial terms between broker and carrier. Proof of delivery is the billing-critical evidence that the consignee received the freight.

A delivered shipment without POD remains `Delivered` and appears in an exception workflow. Uploading POD to a delivered shipment makes it `ReadyToInvoice` in the same application use case. Uploading other document types does not change shipment status.

Invoicing is intentionally small: only `ReadyToInvoice` may become `Invoiced`. The invoice stores a timestamp and customer invoice amount. That amount is the shipment’s base customer charge plus customer-side additional charge components. Carrier pay and carrier-side charge components belong to a separate payable obligation and never reduce the invoice amount.

Metadata creation and file storage cannot be perfectly atomic with local disk. The application will use compensating cleanup and clear error reporting, keeping storage behind an interface for later replacement.

