
-- =============================================
-- OnlineShop - Project 1: Orders
-- Database schema
-- Microsoft SQL Server
-- =============================================

IF DB_ID(N'OnlineShopOrders') IS NULL
BEGIN
    CREATE DATABASE OnlineShopOrders;
END;
GO

USE OnlineShopOrders;
GO

-- =============================================
-- 1. Customers
-- Покупці інтернет-магазину
-- =============================================

CREATE TABLE dbo.Customers
(
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    Phone NVARCHAR(30) NULL,

    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_Customers_CreatedAt DEFAULT SYSUTCDATETIME(),

    UpdatedAt DATETIME2 NULL,

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Customers_IsDeleted DEFAULT 0
);
GO

-- =============================================
-- 2. Products
-- Локальна копія інформації про товари
-- =============================================

CREATE TABLE dbo.Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    SKU NVARCHAR(50) NOT NULL UNIQUE,
    Price DECIMAL(12,2) NOT NULL,
    IsAvailable BIT NOT NULL
        CONSTRAINT DF_Products_IsAvailable DEFAULT 1,

    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_Products_CreatedAt DEFAULT SYSUTCDATETIME(),

    UpdatedAt DATETIME2 NULL,

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Products_IsDeleted DEFAULT 0,

    CONSTRAINT CK_Products_Price CHECK (Price >= 0)
);
GO

-- =============================================
-- 3. Promotions
-- Акції та знижки
-- =============================================

CREATE TABLE dbo.Promotions
(
    PromotionId INT IDENTITY(1,1) PRIMARY KEY,
    PromotionName NVARCHAR(150) NOT NULL,
    DiscountPercent DECIMAL(5,2) NOT NULL,
    StartDate DATETIME2 NOT NULL,
    EndDate DATETIME2 NOT NULL,
    IsActive BIT NOT NULL
        CONSTRAINT DF_Promotions_IsActive DEFAULT 1,

    CONSTRAINT CK_Promotions_Discount
        CHECK (DiscountPercent > 0 AND DiscountPercent <= 100),

    CONSTRAINT CK_Promotions_Dates
        CHECK (EndDate > StartDate)
);
GO

-- =============================================
-- 4. Orders
-- Замовлення покупців
-- =============================================

CREATE TABLE dbo.Orders
(
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderNumber NVARCHAR(30) NOT NULL UNIQUE,
    CustomerId INT NOT NULL,
    PromotionId INT NULL,

    OrderDate DATETIME2 NOT NULL
        CONSTRAINT DF_Orders_OrderDate DEFAULT SYSUTCDATETIME(),

    Status NVARCHAR(30) NOT NULL
        CONSTRAINT DF_Orders_Status DEFAULT N'New',

    TotalAmount DECIMAL(12,2) NOT NULL,

    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_Orders_CreatedAt DEFAULT SYSUTCDATETIME(),

    UpdatedAt DATETIME2 NULL,

    IsDeleted BIT NOT NULL
        CONSTRAINT DF_Orders_IsDeleted DEFAULT 0,

    RowVersion ROWVERSION,

    CONSTRAINT FK_Orders_Customers
        FOREIGN KEY (CustomerId)
        REFERENCES dbo.Customers(CustomerId),

    CONSTRAINT FK_Orders_Promotions
        FOREIGN KEY (PromotionId)
        REFERENCES dbo.Promotions(PromotionId),

    CONSTRAINT CK_Orders_TotalAmount
        CHECK (TotalAmount >= 0),

    CONSTRAINT CK_Orders_Status
        CHECK (Status IN
        (N'New', N'Processing', N'Shipped',
         N'Delivered', N'Cancelled'))
);
GO

-- =============================================
-- 5. OrderDetails
-- Деталі доставки замовлення
-- Зв'язок 1:1 з Orders
-- =============================================

CREATE TABLE dbo.OrderDetails
(
    OrderId INT PRIMARY KEY,
    RecipientName NVARCHAR(200) NOT NULL,
    DeliveryAddress NVARCHAR(300) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    PostalCode NVARCHAR(20) NULL,
    DeliveryMethod NVARCHAR(50) NOT NULL,
    CustomerComment NVARCHAR(500) NULL,

    CONSTRAINT FK_OrderDetails_Orders
        FOREIGN KEY (OrderId)
        REFERENCES dbo.Orders(OrderId)
);
GO

-- =============================================
-- 6. OrderItems
-- Товари в замовленнях
-- Зв'язок M:N між Orders та Products
-- =============================================

CREATE TABLE dbo.OrderItems
(
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,

    Quantity INT NOT NULL,
    UnitPrice DECIMAL(12,2) NOT NULL,

    CONSTRAINT FK_OrderItems_Orders
        FOREIGN KEY (OrderId)
        REFERENCES dbo.Orders(OrderId),

    CONSTRAINT FK_OrderItems_Products
        FOREIGN KEY (ProductId)
        REFERENCES dbo.Products(ProductId),

    CONSTRAINT CK_OrderItems_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_OrderItems_UnitPrice
        CHECK (UnitPrice >= 0),

    CONSTRAINT UQ_OrderItems_Order_Product
        UNIQUE (OrderId, ProductId)
);
GO

-- =============================================
-- 7. OrderStatusHistory
-- Історія зміни статусів замовлення
-- =============================================

CREATE TABLE dbo.OrderStatusHistory
(
    HistoryId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    OldStatus NVARCHAR(30) NULL,
    NewStatus NVARCHAR(30) NOT NULL,
    ChangedAt DATETIME2 NOT NULL
        CONSTRAINT DF_StatusHistory_ChangedAt
        DEFAULT SYSUTCDATETIME(),
    Comment NVARCHAR(300) NULL,

    CONSTRAINT FK_StatusHistory_Orders
        FOREIGN KEY (OrderId)
        REFERENCES dbo.Orders(OrderId)
);
GO

-- =============================================
-- 8. PaymentRecords
-- Інформація про оплати
-- =============================================

CREATE TABLE dbo.PaymentRecords
(
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL UNIQUE,
    Amount DECIMAL(12,2) NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL,
    PaymentStatus NVARCHAR(30) NOT NULL,
    TransactionCode NVARCHAR(100) NULL,

    PaidAt DATETIME2 NULL,

    CONSTRAINT FK_PaymentRecords_Orders
        FOREIGN KEY (OrderId)
        REFERENCES dbo.Orders(OrderId),

    CONSTRAINT CK_PaymentRecords_Amount
        CHECK (Amount >= 0),

    CONSTRAINT CK_PaymentRecords_Status
        CHECK (PaymentStatus IN
        (N'Pending', N'Paid', N'Failed', N'Refunded'))
);
GO

-- =============================================
-- Індекси для швидшого пошуку
-- =============================================

CREATE INDEX IX_Orders_CustomerId
ON dbo.Orders(CustomerId);

CREATE INDEX IX_Orders_OrderDate
ON dbo.Orders(OrderDate);

CREATE INDEX IX_OrderItems_ProductId
ON dbo.OrderItems(ProductId);

CREATE INDEX IX_StatusHistory_OrderId
ON dbo.OrderStatusHistory(OrderId);

CREATE INDEX IX_Customers_Email
ON dbo.Customers(Email);
GO
