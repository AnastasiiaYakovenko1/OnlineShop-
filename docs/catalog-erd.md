
# ERD — Product Catalog

## Структура каталогу

```mermaid
erDiagram
    Products ||--o{ OrderItems : appears_in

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

    OrderItems {
        int OrderItemId PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }
```

## Опис сутностей

### Products

Зберігає інформацію про товари:
- ProductId — унікальний ідентифікатор;
- ProductName — назва товару;
- SKU — артикул;
- Price — ціна;
- IsAvailable — доступність товару;
- CreatedAt — дата створення;
- UpdatedAt — дата оновлення;
- IsDeleted — ознака видалення.

### OrderItems

Зберігає товари, додані до замовлень:
- OrderItemId — ідентифікатор позиції;
- OrderId — ідентифікатор замовлення;
- ProductId — ідентифікатор товару;
- Quantity — кількість;
- UnitPrice — ціна на момент замовлення.

## Зв'язок

Один товар може зустрічатися в багатьох позиціях замовлень.
Таблиця OrderItems пов'язує каталог товарів із замовленнями.
