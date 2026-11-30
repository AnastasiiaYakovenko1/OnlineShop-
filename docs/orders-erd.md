
# ERD — Orders Database

## Сутності та зв'язки

```mermaid
erDiagram
    Customers ||--o{ Orders : places
    Promotions ||--o{ Orders : applies
    Orders ||--|| OrderDetails : has
    Orders ||--o{ OrderItems : contains
    Products ||--o{ OrderItems : included_in
    Orders ||--o{ OrderStatusHistory : tracks
    Orders ||--o| PaymentRecords : has

    Customers {
        int CustomerId PK
        string FirstName
        string LastName
        string Email
        string Phone
        datetime CreatedAt
        datetime UpdatedAt
        bool IsDeleted
    }

    Orders {
        int OrderId PK
        string OrderNumber
        int CustomerId FK
        int PromotionId FK
        datetime OrderDate
        string Status
        decimal TotalAmount
        datetime CreatedAt
        datetime UpdatedAt
        bool IsDeleted
        binary RowVersion
    }

    OrderDetails {
        int OrderId PK,FK
        string RecipientName
        string DeliveryAddress
        string City
        string PostalCode
        string DeliveryMethod
        string CustomerComment
    }

    OrderItems {
        int OrderItemId PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }

    OrderStatusHistory {
        int HistoryId PK
        int OrderId FK
        string OldStatus
        string NewStatus
        datetime ChangedAt
        string Comment
    }

    PaymentRecords {
        int PaymentId PK
        int OrderId FK
        decimal Amount
        string PaymentMethod
        string PaymentStatus
        string TransactionCode
        datetime PaidAt
    }

    Products {
        int ProductId PK
        string ProductName
        string SKU
        decimal Price
        bool IsAvailable
        datetime CreatedAt
        datetime UpdatedAt
        bool IsDeleted
    }

    Promotions {
        int PromotionId PK
        string PromotionName
        decimal DiscountPercent
        datetime StartDate
        datetime EndDate
        bool IsActive
    }
```

## Опис

- Customers — покупці магазину.
- Orders — замовлення покупців.
- OrderDetails — інформація про доставку.
- OrderItems — товари в замовленні.
- Products — каталог товарів.
- Promotions — акційні пропозиції.
- OrderStatusHistory — історія зміни статусів.
- PaymentRecords — інформація про оплату.

PaymentRecords має унікальний зв'язок із Orders за OrderId.
