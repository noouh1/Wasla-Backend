
```mermaid
erDiagram
    CUSTOMER ||--o{ ADDRESS : has
    ADDRESS ||--o{ SHIPMENT : pickup_at
    ADDRESS ||--o{ SHIPMENT : delivered_to
    CUSTOMER ||--o{ SHIPMENT : places
    ZONE ||--o{ ADDRESS : contains
    ZONE ||--o{ ZONE : parent_of
    ZONE ||--o{ RATE_CARD : priced_by
    COURIER ||--o{ SHIPMENT : delivers
    CARRIER ||--o{ SHIPMENT : carries
    SHIPMENT ||--o{ SHIPMENT_STATUS_HISTORY : has
    SHIPMENT ||--o{ QUOTE : quoted_by
    SHIPMENT ||--o| INVOICE : billed_as
    SHIPMENT ||--o{ ATTACHMENT : has
    INVOICE ||--|{ INVOICE_LINE_ITEM : contains
    INVOICE ||--o{ PAYMENT : paid_by

    CUSTOMER {
        int Id PK
        string Name
        string Phone
        string Email
    }
    ADDRESS {
        int Id PK
        string Street
        string City
        int ZoneId FK
        int CustomerId FK
    }
    ZONE {
        int Id PK
        string Name
        int ParentZoneId FK
    }
    COURIER {
        int Id PK
        string Name
        string Phone
        string PlateNo
        bool IsActive
    }
    CARRIER {
        int Id PK
        string Name
        string ContractNo
    }
    SHIPMENT {
        int Id PK
        int CustomerId FK
        int PickupAddressId FK
        int DeliveryAddressId FK
        string PickupAddressText
        string DeliveryAddressText
        int CourierId FK
        int CarrierId FK
        decimal WeightKg
        string ReceiverName
        string ReceiverPhone
        string Status
    }
    SHIPMENT_STATUS_HISTORY {
        int Id PK
        int ShipmentId FK
        int CourierId FK
        string Status
        datetime ChangedAt
    }
    RATE_CARD {
        int Id PK
        int ZoneId FK
        decimal WeightFrom
        decimal WeightTo
        decimal Price
        datetime EffectiveFrom
        datetime EffectiveTo
    }
    QUOTE {
        int Id PK
        int ShipmentId FK
        int RateCardId FK
        decimal Amount
        string Currency
        string Status
        datetime CreatedAt
    }
    INVOICE {
        int Id PK
        int ShipmentId FK
        int CustomerId FK
        decimal Subtotal
        decimal Discount
        decimal Tax
        decimal Total
        string Status
        datetime IssuedAt
    }
    INVOICE_LINE_ITEM {
        int Id PK
        int InvoiceId FK
        string Description
        decimal Quantity
        decimal UnitPrice
    }
    PAYMENT {
        int Id PK
        int InvoiceId FK
        decimal Amount
        string Method
        string ProviderRef
        string Status
        datetime PaidAt
    }
    ATTACHMENT {
        int Id PK
        int ShipmentId FK
        string FileName
        string ContentType
        long SizeBytes
        string StoragePath
        datetime UploadedAt
    }
    AUDIT_LOG {
        int Id PK
        string EntityName
        int EntityId
        string Action
        string OldValues
        string NewValues
        int UserId FK
        datetime CreatedAt
    }
```