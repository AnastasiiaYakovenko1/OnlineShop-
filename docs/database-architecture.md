
# Database Architecture

## Загальна інформація

Проєкт OnlineShop використовує Microsoft SQL Server як реляційну систему управління базами даних.

Назва бази даних: OnlineShopOrders.

## Архітектура доступу до даних

```mermaid
flowchart TD
    API[Orders.Api]
    BLL[Orders.Bll]
    UOW[Unit of Work]
    DAL[Orders.Dal]
    SESSION[DbSession]
    DB[(SQL Server)]

    API --> BLL
    BLL --> UOW
    UOW --> DAL
    DAL --> SESSION
    SESSION --> DB
```

## Доступ до даних

У DAL використовуються два підходи:

### ADO.NET

PaymentRepository використовує:
- SqlConnection;
- SqlCommand;
- SqlParameter;
- SqlDataReader;
- асинхронне виконання запитів.

### Dapper

OrderRepository та CustomerRepository використовують:
- параметризовані SQL-запити;
- BaseDapperRepository;
- автоматичне відображення результатів на об'єкти C#.

## Транзакції

Для управління транзакціями використовується Unit of Work.

DbSession забезпечує:
- спільне підключення SqlConnection;
- спільну SqlTransaction;
- відкриття підключення;
- підтвердження транзакції;
- відкат транзакції.

## SQL Stored Procedures

У базі даних використовуються процедури:

1. dbo.CreateOrder
2. dbo.AddOrderItem
3. dbo.ChangeOrderStatus
4. dbo.GetCustomerOrders
5. dbo.RegisterPayment

Вони забезпечують виконання основних операцій із замовленнями та оплатами.
