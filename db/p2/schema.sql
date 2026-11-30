
-- =============================================
-- OnlineShop - Project 2: Catalog
-- Database schema
-- Microsoft SQL Server
-- =============================================

IF DB_ID(N'OnlineShopCatalog') IS NULL
BEGIN
    CREATE DATABASE OnlineShopCatalog;
END;
GO

USE OnlineShopCatalog;
GO

-- =============================================
-- 1. Categories
-- Категорії товарів
-- =============================================

CREATE TABLE dbo.Categories
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL,
    ParentCategoryId INT NULL,

    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_Categories_CreatedAt
        DEFAULT SYSUTCDATETIME(),

    CONSTRAINT FK_Categories_Parent
        FOREIGN KEY (ParentCategoryId)
        REFERENCES dbo.Categories(CategoryId)
);
GO

-- =============================================
-- 2. Products
-- Товари каталогу
-- =============================================

CREATE TABLE dbo.Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    SKU NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(MAX) NULL,
    Price DECIMAL(12,2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,

    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_CatalogProducts_CreatedAt
        DEFAULT SYSUTCDATETIME(),

    UpdatedAt DATETIME2 NULL,

    CONSTRAINT CK_CatalogProducts_Price
        CHECK (Price >= 0),

    CONSTRAINT CK_CatalogProducts_Stock
        CHECK (StockQuantity >= 0)
);
GO

-- =============================================
-- 3. ProductCategories
-- Зв'язок M:N між товарами та категоріями
-- =============================================

CREATE TABLE dbo.ProductCategories
(
    ProductId INT NOT NULL,
    CategoryId INT NOT NULL,
    AssignedAt DATETIME2 NOT NULL
        DEFAULT SYSUTCDATETIME(),
    IsPrimary BIT NOT NULL DEFAULT 0,

    CONSTRAINT PK_ProductCategories
        PRIMARY KEY (ProductId, CategoryId),

    CONSTRAINT FK_ProductCategories_Products
        FOREIGN KEY (ProductId)
        REFERENCES dbo.Products(ProductId),

    CONSTRAINT FK_ProductCategories_Categories
        FOREIGN KEY (CategoryId)
        REFERENCES dbo.Categories(CategoryId)
);
GO

-- =============================================
-- 4. ProductDetails
-- Додаткові характеристики товару
-- Зв'язок 1:1 з Products
-- =============================================

CREATE TABLE dbo.ProductDetails
(
    ProductId INT PRIMARY KEY,
    Brand NVARCHAR(100) NULL,
    Model NVARCHAR(100) NULL,
    Color NVARCHAR(50) NULL,
    Weight DECIMAL(8,2) NULL,
    WarrantyMonths INT NOT NULL DEFAULT 12,

    CONSTRAINT FK_ProductDetails_Products
        FOREIGN KEY (ProductId)
        REFERENCES dbo.Products(ProductId),

    CONSTRAINT CK_ProductDetails_Weight
        CHECK (Weight IS NULL OR Weight > 0),

    CONSTRAINT CK_ProductDetails_Warranty
        CHECK (WarrantyMonths >= 0)
);
GO

-- =============================================
-- 5. ProductImages
-- Зображення товарів
-- Зв'язок 1:N з Products
-- =============================================

CREATE TABLE dbo.ProductImages
(
    ImageId INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    ImageUrl NVARCHAR(500) NOT NULL,
    AltText NVARCHAR(200) NULL,
    IsMain BIT NOT NULL DEFAULT 0,
    DisplayOrder INT NOT NULL DEFAULT 0,

    CONSTRAINT FK_ProductImages_Products
        FOREIGN KEY (ProductId)
        REFERENCES dbo.Products(ProductId),

    CONSTRAINT CK_ProductImages_DisplayOrder
        CHECK (DisplayOrder >= 0)
);
GO

-- =============================================
-- Індекси
-- =============================================

CREATE INDEX IX_Products_ProductName
ON dbo.Products(ProductName);

CREATE INDEX IX_Products_Price
ON dbo.Products(Price);

CREATE INDEX IX_ProductCategories_CategoryId
ON dbo.ProductCategories(CategoryId);

CREATE INDEX IX_ProductImages_ProductId
ON dbo.ProductImages(ProductId);
GO
