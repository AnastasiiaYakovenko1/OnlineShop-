
USE OnlineShopOrders;
GO

-- =============================================
-- 1. CreateOrder
-- Створення нового замовлення
-- =============================================

CREATE OR ALTER PROCEDURE dbo.CreateOrder
    @OrderNumber NVARCHAR(30),
    @CustomerId INT,
    @TotalAmount DECIMAL(12,2),
    @OrderId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @OrderNumber IS NULL OR LTRIM(RTRIM(@OrderNumber)) = ''
        THROW 50001, 'Order number is required.', 1;

    IF @CustomerId IS NULL
        THROW 50002, 'Customer ID is required.', 1;

    IF @TotalAmount IS NULL OR @TotalAmount < 0
        THROW 50003, 'Invalid order total amount.', 1;

    INSERT INTO dbo.Orders
        (OrderNumber, CustomerId, TotalAmount)
    VALUES
        (@OrderNumber, @CustomerId, @TotalAmount);

    SET @OrderId = CONVERT(INT, SCOPE_IDENTITY());
END;
GO

-- =============================================
-- 2. AddOrderItem
-- Додавання товару до замовлення
-- =============================================

CREATE OR ALTER PROCEDURE dbo.AddOrderItem
    @OrderId INT,
    @ProductId INT,
    @Quantity INT,
    @UnitPrice DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @OrderId IS NULL OR @ProductId IS NULL
        THROW 50004, 'Order ID and Product ID are required.', 1;

    IF @Quantity IS NULL OR @Quantity <= 0
        THROW 50005, 'Quantity must be greater than zero.', 1;

    IF @UnitPrice IS NULL OR @UnitPrice < 0
        THROW 50006, 'Invalid unit price.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM dbo.Orders
            WHERE OrderId = @OrderId
              AND IsDeleted = 0
        )
            THROW 50007, 'Order not found.', 1;

        INSERT INTO dbo.OrderItems
            (OrderId, ProductId, Quantity, UnitPrice)
        VALUES
            (@OrderId, @ProductId, @Quantity, @UnitPrice);

        UPDATE dbo.Orders
        SET TotalAmount = TotalAmount + (@Quantity * @UnitPrice),
            UpdatedAt = SYSUTCDATETIME()
        WHERE OrderId = @OrderId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

-- =============================================
-- 3. ChangeOrderStatus
-- Зміна статусу замовлення з транзакцією
-- =============================================

CREATE OR ALTER PROCEDURE dbo.ChangeOrderStatus
    @OrderId INT,
    @NewStatus NVARCHAR(30),
    @Comment NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OldStatus NVARCHAR(30);

        SELECT @OldStatus = Status
        FROM dbo.Orders
        WHERE OrderId = @OrderId;

        IF @OldStatus IS NULL
            THROW 50008, 'Order not found.', 1;

        IF @NewStatus IS NULL OR @NewStatus NOT IN
            (N'New', N'Processing', N'Shipped',
             N'Delivered', N'Cancelled')
            THROW 50009, 'Invalid order status.', 1;

        UPDATE dbo.Orders
        SET Status = @NewStatus,
            UpdatedAt = SYSUTCDATETIME()
        WHERE OrderId = @OrderId;

        INSERT INTO dbo.OrderStatusHistory
            (OrderId, OldStatus, NewStatus, Comment)
        VALUES
            (@OrderId, @OldStatus, @NewStatus, @Comment);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

-- =============================================
-- 4. GetCustomerOrders
-- Отримання замовлень покупця
-- =============================================

CREATE OR ALTER PROCEDURE dbo.GetCustomerOrders
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        OrderId,
        OrderNumber,
        OrderDate,
        Status,
        TotalAmount
    FROM dbo.Orders
    WHERE CustomerId = @CustomerId
      AND IsDeleted = 0
    ORDER BY OrderDate DESC;
END;
GO

-- =============================================
-- 5. RegisterPayment
-- Реєстрація оплати
-- =============================================

CREATE OR ALTER PROCEDURE dbo.RegisterPayment
    @OrderId INT,
    @Amount DECIMAL(12,2),
    @PaymentMethod NVARCHAR(50),
    @PaymentStatus NVARCHAR(30),
    @TransactionCode NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @OrderId IS NULL
        THROW 50010, 'Order ID is required.', 1;

    IF @Amount IS NULL OR @Amount < 0
        THROW 50011, 'Invalid payment amount.', 1;

    IF @PaymentMethod IS NULL OR LTRIM(RTRIM(@PaymentMethod)) = ''
        THROW 50012, 'Payment method is required.', 1;

    IF @PaymentStatus IS NULL OR @PaymentStatus NOT IN
        (N'Pending', N'Paid', N'Failed', N'Refunded')
        THROW 50013, 'Invalid payment status.', 1;

    INSERT INTO dbo.PaymentRecords
        (OrderId, Amount, PaymentMethod,
         PaymentStatus, TransactionCode, PaidAt)
    VALUES
        (@OrderId, @Amount, @PaymentMethod,
         @PaymentStatus, @TransactionCode,
         CASE WHEN @PaymentStatus = N'Paid'
              THEN SYSUTCDATETIME()
              ELSE NULL
         END);
END;
GO
