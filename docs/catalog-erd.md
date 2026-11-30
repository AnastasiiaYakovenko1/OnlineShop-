
# ER-діаграма — Catalog

## Призначення

База даних Catalog призначена для зберігання каталогу
товарів інтернет-магазину, категорій, характеристик
та зображень.

## ER-діаграма

```mermaid
erDiagram
    Products ||--o{ ProductCategories : belongs
    Categories ||--o{ ProductCategories : contains
    Products ||--|| ProductDetails : has
    Products ||--o{ ProductImages : displays
    Categories o|--o{ Categories : parent

    Products {
        int ProductId PK
        string ProductName
        string SKU
        string Description
        decimal Price
        int StockQuantity
        boolean IsActive
    }

    Categories {
        int CategoryId PK
        string CategoryName
        string Description
        int ParentCategoryId FK
    }

    ProductCategories {
        int ProductId PK, FK
        int CategoryId PK, FK
        datetime AssignedAt
        boolean IsPrimary
    }

    ProductDetails {
        int ProductId PK, FK
        string Brand
        string Model
        string Color
        decimal Weight
        int WarrantyMonths
    }

    ProductImages {
        int ImageId PK
        int ProductId FK
        string ImageUrl
        string AltText
        boolean IsMain
        int DisplayOrder
    }
```

## Типи зв'язків

- Products — ProductDetails: один до одного (1:1).
- Products — ProductImages: один до багатьох (1:N).
- Products — Categories: багато до багатьох (M:N)
  через ProductCategories.
- Categories — Categories: ієрархічний зв'язок
  через ParentCategoryId. Одна категорія може мати
  батьківську категорію та дочірні категорії.
