# Практична робота №3 — EF Core

Для Лабораторної №3 додано окремий сервіс `Services/OrdersEf`, який використовує Entity Framework Core 8 (Code-First), Fluent API, LINQ to Entities та SQL Server. Сервіс працює з окремою базою `OnlineShopOrdersEf`, щоб не змінювати базу попередніх лабораторних.

## Шари
- `OrdersEf.Domain` — сутності та інкапсульовані бізнес-правила.
- `OrdersEf.Dal` — AppDbContext, Fluent API конфігурації, EF-репозиторії, міграція, seed та Unit of Work.
- `OrdersEf.Bll` — DTO, AutoMapper, FluentValidation, бізнес-сервіс і специфікації.
- `OrdersEf.Api` — контролери, Swagger, ProblemDetails та Serilog.

## Демонстрація завантаження пов'язаних даних
- Eager Loading: `OrderRepository.GetWithDetailsAsync` використовує Include/ThenInclude.
- Explicit Loading: `CustomerRepository.GetWithOrdersExplicitAsync` завантажує покупця, а потім замовлення окремим запитом.
- M:N: `OrderItemRepository.GetProductsPurchasedByCustomerAsync` виконує LINQ-запит через проміжну сутність `OrderItem`, яка зберігає Quantity та UnitPrice.

## Запуск та міграції
Налаштуйте рядок підключення в `Services/OrdersEf/OrdersEf.Api/appsettings.json`. Команди міграцій наведені в `db/p2/README.md`. Для запуску потрібні .NET 8 SDK та SQL Server. Swagger доступний за `/swagger`.

## API
- `GET /api/orders?page=1&pageSize=10&status=New&sortBy=date&sortDir=desc`
- `GET /api/orders/{id}`
- `POST /api/orders`

Пагінація повертає `items`, `totalCount`, `page`, `pageSize`, `totalPages`, `hasNext`, `hasPrevious`.
