
-- =============================================
-- OnlineShop - Project 2: Catalog
-- Seed data
-- Microsoft SQL Server
-- =============================================

USE OnlineShopCatalog;
GO

-- =============================================
-- 1. Categories
-- =============================================

IF NOT EXISTS (
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = N'Electronics'
)
BEGIN
    INSERT INTO dbo.Categories (CategoryName, Description)
    VALUES (N'Electronics', N'Electronic devices and gadgets');
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = N'Smartphones'
)
BEGIN
    INSERT INTO dbo.Categories
        (CategoryName, Description, ParentCategoryId)
    SELECT
        N'Smartphones',
        N'Mobile phones and smartphones',
        CategoryId
    FROM dbo.Categories
    WHERE CategoryName = N'Electronics';
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = N'Laptops'
)
BEGIN
    INSERT INTO dbo.Categories
        (CategoryName, Description, ParentCategoryId)
    SELECT
        N'Laptops',
        N'Portable computers',
        CategoryId
    FROM dbo.Categories
    WHERE CategoryName = N'Electronics';
END;
GO

IF NOT EXISTS (
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = N'Accessories'
)
BEGIN
    INSERT INTO dbo.Categories
        (CategoryName, Description)
    VALUES
        (N'Accessories', N'Accessories for electronic devices');
END;
GO

-- =============================================
-- 2. Products
-- =============================================

IF NOT EXISTS (
    SELECT 1 FROM dbo.Products WHERE SKU = N'PHONE-001'
)
BEGIN
    INSERT INTO dbo.Products
        (ProductName, SKU, Description, Price, StockQuantity, IsActive)
    VALUES
        (N'Samsung Galaxy S24',
         N'PHONE-001',
         N'Android smartphone with advanced camera',
         32999.00, 15, 1);
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Products WHERE SKU = N'PHONE-002'
)
BEGIN
    INSERT INTO dbo.Products
        (ProductName, SKU, Description, Price, StockQuantity, IsActive)
    VALUES
        (N'iPhone 15',
         N'PHONE-002',
         N'Apple smartphone with modern design',
         39999.00, 10, 1);
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Products WHERE SKU = N'LAPTOP-001'
)
BEGIN
    INSERT INTO dbo.Products
        (ProductName, SKU, Description, Price, StockQuantity, IsActive)
    VALUES
        (N'Lenovo IdeaPad 5',
         N'LAPTOP-001',
         N'Laptop for work and study',
         28999.00, 8, 1);
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Products WHERE SKU = N'ACC-001'
)
BEGIN
    INSERT INTO dbo.Products
        (ProductName, SKU, Description, Price, StockQuantity, IsActive)
    VALUES
        (N'Wireless Headphones',
         N'ACC-001',
         N'Wireless headphones with Bluetooth',
         2499.00, 25, 1);
END;
GO

-- =============================================
-- 3. ProductCategories
-- Many-to-many relationship
-- =============================================

INSERT INTO dbo.ProductCategories
    (ProductId, CategoryId, IsPrimary)
SELECT
    p.ProductId,
    c.CategoryId,
    mapping.IsPrimary
FROM
(
    SELECT N'PHONE-001' AS SKU, N'Smartphones' AS CategoryName, CAST(1 AS BIT) AS IsPrimary
    UNION ALL
    SELECT N'PHONE-001', N'Electronics', CAST(0 AS BIT)
    UNION ALL
    SELECT N'PHONE-002', N'Smartphones', CAST(1 AS BIT)
    UNION ALL
    SELECT N'PHONE-002', N'Electronics', CAST(0 AS BIT)
    UNION ALL
    SELECT N'LAPTOP-001', N'Laptops', CAST(1 AS BIT)
    UNION ALL
    SELECT N'LAPTOP-001', N'Electronics', CAST(0 AS BIT)
    UNION ALL
    SELECT N'ACC-001', N'Accessories', CAST(1 AS BIT)
) AS mapping
INNER JOIN dbo.Products p
    ON p.SKU = mapping.SKU
INNER JOIN dbo.Categories c
    ON c.CategoryName = mapping.CategoryName
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.ProductCategories pc
    WHERE pc.ProductId = p.ProductId
      AND pc.CategoryId = c.CategoryId
);
GO

-- =============================================
-- 4. ProductDetails
-- One-to-one relationship
-- =============================================

INSERT INTO dbo.ProductDetails
    (ProductId, Brand, Model, Color, Weight, WarrantyMonths)
SELECT
    p.ProductId,
    details.Brand,
    details.Model,
    details.Color,
    details.Weight,
    details.WarrantyMonths
FROM
(
    SELECT N'PHONE-001' AS SKU, N'Samsung' AS Brand,
           N'Galaxy S24' AS Model, N'Black' AS Color,
           CAST(0.17 AS DECIMAL(8,2)) AS Weight, 24 AS WarrantyMonths
    UNION ALL
    SELECT N'PHONE-002', N'Apple', N'iPhone 15', N'Blue',
           0.17, 12
    UNION ALL
    SELECT N'LAPTOP-001', N'Lenovo', N'IdeaPad 5', N'Grey',
           1.80, 24
    UNION ALL
    SELECT N'ACC-001', N'Generic', N'Wireless Headphones', N'Black',
           0.25, 12
) AS details
INNER JOIN dbo.Products p
    ON p.SKU = details.SKU
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.ProductDetails pd
    WHERE pd.ProductId = p.ProductId
);
GO

-- =============================================
-- 5. ProductImages
-- One-to-many relationship
-- =============================================

INSERT INTO dbo.ProductImages
    (ProductId, ImageUrl, AltText, IsMain, DisplayOrder)
SELECT
    p.ProductId,
    images.ImageUrl,
    images.AltText,
    images.IsMain,
    images.DisplayOrder
FROM
(
    SELECT N'PHONE-001' AS SKU,
           N'https://example.com/images/samsung-s24.jpg' AS ImageUrl,
           N'Samsung Galaxy S24' AS AltText,
           CAST(1 AS BIT) AS IsMain,
           1 AS DisplayOrder
    UNION ALL
    SELECT N'PHONE-002',
           N'https://example.com/images/iphone-15.jpg',
           N'iPhone 15',
           CAST(1 AS BIT),
           1
    UNION ALL
    SELECT N'LAPTOP-001',
           N'https://example.com/images/lenovo-ideapad.jpg',
           N'Lenovo IdeaPad 5',
           CAST(1 AS BIT),
           1
    UNION ALL
    SELECT N'ACC-001',
           N'https://example.com/images/headphones.jpg',
           N'Wireless Headphones',
           CAST(1 AS BIT),
           1
) AS images
INNER JOIN dbo.Products p
    ON p.SKU = images.SKU
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.ProductImages pi
    WHERE pi.ProductId = p.ProductId
      AND pi.ImageUrl = images.ImageUrl
);
GO

PRINT N'Project 2 seed data inserted successfully.';
GO
