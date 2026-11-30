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

## Практичне заняття №04 — Reviews: Clean Architecture + CQRS + MongoDB

### Напрямок залежностей
- Reviews.Domain: сутності, Value Objects, винятки, репозиторний контракт; не залежить від інших проєктів.
- Reviews.Application: MediatR Commands/Queries, FluentValidation, Pipeline Behaviors, DTO та IReviewQueries; залежить лише від Domain.
- Reviews.Infrastructure: MongoDB Driver, MongoDbContext, BSON-мапінг, репозиторії, індекси, seeding; залежить від Application і Domain.
- Reviews.WebApi: контролери через ISender, Swagger, DI, ProblemDetails; залежить від Application та Infrastructure.

### MongoDB
Database `OnlineShopReviews`; collections `reviews`, `discussions`, `ratings`.

У `reviews` збережено модель Лаб. 01: productId, customerId, rating, text, createdAt, productSnapshot{name,priceAtReview,category}, comments[{authorId,text,createdAt}], helpfulVotes, isPublished. Технічні поля: _id, updatedAt, version.

Окремі ідемпотентні `IDataSeeder` реалізації наповнюють reviews, discussions і ratings. Скрипти в `db/p3`: collections.js, seed.js, indexes.js.

### Запуск
1. Запустити MongoDB на localhost:27017.
2. Виконати `mongosh db/p3/collections.js`, потім `mongosh db/p3/seed.js`, потім `mongosh db/p3/indexes.js` з кореня репозиторію.
3. Додати проєкти до існуючого Platform.slnx.
4. Запустити `Reviews.WebApi`; Swagger: `/swagger`.

### API
GET `/api/reviews?productId=PHONE-001&page=1&pageSize=20`
GET `/api/reviews/{id}`
POST `/api/reviews`
PUT `/api/reviews/{id}` (з `If-Match: "0"`)
DELETE `/api/reviews/{id}` (з `If-Match: "0"`)

Проєкт підготовлено для .NET 8. Перед демонстрацією необхідно виконати збірку та перевірити підключення до MongoDB у середовищі з .NET 8 SDK.
