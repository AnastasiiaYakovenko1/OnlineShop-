# OnlineShop — Практична робота №2

## 1. Опис проєкту

OnlineShop — інформаційна система для управління інтернет-магазином. Проєкт продовжує практичну роботу №1 та реалізує трирівневу архітектуру ASP.NET Core Web API із використанням ADO.NET, Dapper та SQL Server.

Основні функціональні можливості:
- створення та отримання замовлень;
- перегляд замовлень покупця;
- зміна статусу замовлення;
- реєстрація оплат;
- отримання інформації про оплату;
- обробка помилок через ProblemDetails.

## 2. Технології

- C# / .NET 8
- ASP.NET Core Web API
- ADO.NET
- Dapper
- Microsoft SQL Server
- AutoMapper
- Swagger / OpenAPI
- .NET Aspire
- SQL Server Stored Procedures

## 3. Архітектура проєкту

Проєкт побудований за трирівневою архітектурою.

### Presentation Layer — Orders.Api

Відповідає за взаємодію із клієнтом:
- HTTP-контролери;
- маршрутизація;
- Swagger;
- обробка винятків;
- формування HTTP-відповідей.

### Business Logic Layer — Orders.Bll

Відповідає за бізнес-логіку:
- DTO;
- сервіси замовлень та оплат;
- перевірка бізнес-правил;
- AutoMapper;
- управління транзакціями через Unit of Work.

### Data Access Layer — Orders.Dal

Відповідає за доступ до SQL Server:
- Generic Repository;
- Dapper-репозиторії;
- ADO.NET-репозиторій;
- спільне підключення до БД;
- транзакції;
- Unit of Work.

### Domain Layer — Orders.Domain

Містить:
- сутності предметної області;
- перерахування статусів;
- доменні винятки.

## 4. Структура проєкту

```text
OnlineShop/
├── Platform.slnx
├── Platform.AppHost/
│   ├── Platform.AppHost.csproj
│   └── Program.cs
├── Services/
│   └── Orders/
│       ├── Orders.Api/
│       ├── Orders.Bll/
│       ├── Orders.Dal/
│       └── Orders.Domain/
├── db/
│   ├── p1/
│   ├── p2/
│   └── p3/
├── docs/
└── README.md
```

## 5. Робота з базою даних

Для роботи використовується Microsoft SQL Server та база даних `OnlineShopOrders`, створена в межах практичної роботи №1.

Рядок підключення задається в `Orders.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "OrdersDatabase": "Server=localhost,1433;Database=OnlineShopOrders;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;"
  }
}
```

Перед запуском необхідно налаштувати власні параметри підключення до SQL Server.

SQL-скрипти першої практичної роботи розташовані в `db/p1/