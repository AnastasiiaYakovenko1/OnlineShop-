
-- =============================================
-- OnlineShop - Project 1: Orders
-- Seed data
-- Microsoft SQL Server
-- =============================================

USE OnlineShopOrders;
GO

-- =============================================
-- 1. Customers
-- =============================================

IF NOT EXISTS (
    SELECT 1 FROM dbo.Customers
    WHERE Email = N'anna@example.com'
)
BEGIN
    INSERT INTO dbo.Customers (FirstName, LastName, Email, Phone)
    VALUES (N'Anna', N'Kovalenko', N'anna@example.com', N'+380501112233');
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Customers
    WHERE Email = N'alex@example.com'
)
BEGIN
    INSERT INTO dbo.Customers (FirstName, LastName, Email, Phone)
    VALUES (N'Alex', N'Petrenko', N'alex@example.com', N'+380671234567');
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Customers
    WHERE Email = N'maria@example.com'
)
BEGIN
    INSERT INTO dbo.Customers (FirstName, LastName, Email, Phone)
    VALUES (N'Maria', N'Shevchenko', N'maria@example.com', N'+380931234567');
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
        (ProductName, SKU, Price, IsAvailable)
    VALUES
        (N'Samsung Galaxy S24', N'PHONE-001', 18999.00, 1);
END;

IF NOT EXISTS (
    SELECT 1 FROM dbo.Products WHERE SKU = N'ACC-001'
)
BEGIN
    INSERT INTO dbo.Products
        (ProductName, SKU, Price, IsAvailable)
    VALUES
        (N'Wireless Headphones', N'ACC-001', 2499.00, 1);
END;
GO

-- =============================================
-- 3. Promotions
-- =============================================

IF NOT EXISTS (
    SELECT 1 FROM dbo.Promotions
    WHERE PromotionName = N'Spring Sale'
)
BEGIN
    INSERT INTO dbo.Promotions
        (PromotionName, DiscountPercent, StartDate, EndDate, IsActive)
    VALUES
        (N'Spring Sale', 10.00,
         '2026-03-01T00:00:00',
         '2027-03-01T00:00:00',
         1);
END;
GO

-- =============================================
-- 4. Orders
-- =============================================

IF NOT EXISTS (
    SELECT 1 FROM dbo.Orders
    WHERE OrderNumber = N'ORD-2026-001'
)
BEGIN
    INSERT INTO dbo.Orders
        (OrderNumber, CustomerId, PromotionId, Status, TotalAmount)
    SELECT
        N'ORD-2026-001',
        c.CustomerId,
        p.PromotionId,
        N'Processing',
        21498.00
    FROM dbo.Customers c
    CROSS JOIN dbo.Promotions p
    WHERE c.Email = N'anna@example.com'
      AND p.PromotionName = N'Spring Sale';
END;
GO

-- =============================================
-- 5. OrderDetails
-- One-to-one relationship with Orders
-- =============================================

INSERT INTO dbo.OrderDetails
    (OrderId, RecipientName, DeliveryAddress, City,
     PostalCode, DeliveryMethod, CustomerComment)
SELECT
    o.OrderId,
    N'Anna Kovalenko',
    N'10 Shevchenka Street',
    N'Kyiv',
    N'01001',
    N'Nova Poshta',
    N'Please call before delivery'
FROM dbo.Orders o
WHERE o.OrderNumber = N'ORD-2026-001'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.OrderDetails od
      WHERE od.OrderId = o.OrderId
  );
GO

-- =============================================
-- 6. OrderItems
-- Many-to-many relationship between Orders and Products
-- =============================================

INSERT INTO dbo.OrderItems
    (OrderId, ProductId, Quantity, UnitPrice)
SELECT
    o.OrderId,
    p.ProductId,
    item.Quantity,
    item.UnitPrice
FROM
(
    SELECT N'PHONE-001' AS SKU, 1 AS Quantity,
           CAST(18999.00 AS DECIMAL(12,2)) AS UnitPrice
    UNION ALL
    SELECT N'ACC-001', 1,
           CAST(2499.00 AS DECIMAL(12,2))
) AS item
INNER JOIN dbo.Products p
    ON p.SKU = item.SKU
CROSS JOIN dbo.Orders o
WHERE o.OrderNumber = N'ORD-2026-001'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.OrderItems oi
      WHERE oi.OrderId = o.OrderId
        AND oi.ProductId = p.ProductId
  );
GO

-- =============================================
-- 7. OrderStatusHistory
-- =============================================

INSERT INTO dbo.OrderStatusHistory
    (OrderId, OldStatus, NewStatus, Comment)
SELECT
    o.OrderId,
    NULL,
    N'New',
    N'Order created'
FROM dbo.Orders o
WHERE o.OrderNumber = N'ORD-2026-001'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.OrderStatusHistory h
      WHERE h.OrderId = o.OrderId
        AND h.OldStatus IS NULL
        AND h.NewStatus = N'New'
  );

INSERT INTO dbo.OrderStatusHistory
    (OrderId, OldStatus, NewStatus, Comment)
SELECT
    o.OrderId,
    N'New',
    N'Processing',
    N'Order processing started'
FROM dbo.Orders o
WHERE o.OrderNumber = N'ORD-2026-001'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.OrderStatusHistory h
      WHERE h.OrderId = o.OrderId
        AND h.OldStatus = N'New'
        AND h.NewStatus = N'Processing'
  );
GO

-- =============================================
-- 8. PaymentRecords
-- One-to-one relationship with Orders
-- =============================================

IF NOT EXISTS (
    SELECT 1
    FROM dbo.PaymentRecords pr
    INNER JOIN dbo.Orders o ON o.OrderId = pr.OrderId
    WHERE o.OrderNumber = N'ORD-2026-001'
)
BEGIN
    INSERT INTO dbo.PaymentRecords
        (OrderId, Amount, PaymentMethod, PaymentStatus,
         TransactionCode, PaidAt)
    SELECT
        o.OrderId,
        21498.00,
        N'Card',
        N'Paid',
        N'TXN-2026-001',
        SYSUTCDATETIME()
    FROM dbo.Orders o
    WHERE o.OrderNumber = N'ORD-2026-001';
END;
GO

PRINT N'Project 1 seed data inserted successfully.';
GO
