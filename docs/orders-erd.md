
# ER-діаграма — Orders

## Призначення

База даних Orders призначена для зберігання інформації
про покупців, замовлення, товари в замовленнях,
оплати та історію зміни статусів.

## ER-діаграма

```mermaid
erDiagram
    Customers ||--o{ Orders : creates
    Promotions o|--o{ Orders : applies
    Orders ||--|| OrderDetails : has
    Orders ||--o{ OrderItems : contains
    Products ||--o{ OrderItems : included
    Orders ||--o{ OrderStatusHistory : tracks
    Orders ||--o| PaymentRecords : has

    Customers {
        int CustomerId PK
        string FirstName
        string LastName
        string Email
        string Phone
    }

    Orders {
        int OrderId PK
        string OrderNumber
        int CustomerId FK
        int PromotionId FK
        decimal TotalAmount
        string Status
    }

    OrderDetails {
        int OrderId PK, FK
        string RecipientName
        string DeliveryAddress
        string City
    }

    Products {
        int ProductId PK
        string ProductName
        string SKU
        decimal Price
    }

    OrderItems {
        int OrderItemId PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }

    Promotions {
        int PromotionId PK
        string PromotionName
        decimal DiscountPercent
    }

    OrderStatusHistory {
        int HistoryId PK
        int OrderId FK
        string OldStatus
        string NewStatus
    }

    PaymentRecords {
        int PaymentId PK
        int OrderId FK
        decimal Amount
        string PaymentStatus
    }
```

## Типи зв'язків

- Customers — Orders: один до багатьох (1:N).
- Promotions — Orders: одна акція може використовуватися в багатьох замовленнях; замовлення може не мати акції.
- Orders — OrderDetails: один до одного (1:1).
- Orders — Products: багато до багатьох (M:N)
  через OrderItems.
- Orders — OrderStatusHistory: один до багатьох (1:N).
- Orders — PaymentRecords: один до одного (1:0..1), оплата може бути відсутня.
