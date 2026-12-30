```mermaid
erDiagram
CUSTOMER ||--o{ SHIPMENT : places
SHIPMENT ||--o{ SHIPMENT_STATUS_HISTORY : has

    CUSTOMER {
        int Id PK
        string Name
        string Phone
    }
    SHIPMENT {
        int Id PK
        int CustomerId FK
        decimal WeightKg
    }
    SHIPMENT_STATUS_HISTORY {
        int Id PK
        int ShipmentId FK
        string Status
        datetime ChangedAt
    }
```