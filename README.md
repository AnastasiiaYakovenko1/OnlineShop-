
# OnlineShop — Integrated Microservices Platform

## Опис проєкту

OnlineShop — інтегрована платформа електронної комерції, побудована на основі мікросервісної архітектури з використанням .NET 8 та .NET Aspire.

Платформа об'єднує три основні мікросервіси:
- **Orders** — управління замовленнями.
- **Catalog** — управління товарами каталогу.
- **Reviews** — управління відгуками.

## Архітектура

Проєкт містить такі компоненти:

- **Platform.AppHost** — запуск і оркестрація всіх сервісів.
- **Platform.ServiceDefaults** — спільні налаштування логування, моніторингу та Service Discovery.
- **Platform.ApiGateway** — єдина точка входу до API на базі YARP.
- **Platform.Aggregator** — агрегування даних із декількох мікросервісів.
- **Orders API** — робота із замовленнями.
- **Catalog API** — робота з товарами.
- **Reviews API** — робота з відгуками.

## Технології

- .NET 8
- C#
- .NET Aspire 8.2.2
- ASP.NET Core Web API
- SQL Server
- Entity Framework Core
- ADO.NET / Dapper
- MongoDB
- YARP Reverse Proxy
- Serilog
- OpenTelemetry
- HTTP Resilience

## Бази даних

| Сервіс | База даних | Технологія |
|---|---|---|
| Orders | OnlineShopOrders | SQL Server |
| Catalog | OnlineShopCatalog | SQL Server |
| Reviews | OnlineShopReviews | MongoDB |

Для SQL Server і MongoDB передбачені постійні Docker volumes.

## API Gateway

Gateway доступний через порт **5000**.

Маршрути:
- `/api/orders/{**catch-all}` — Orders API.
- `/api/products/{**catch-all}` — Catalog API.
- `/api/reviews/{**catch-all}` — Reviews API.
- `/api/aggregator/{**catch-all}` — Aggregator.

## Aggregator

Aggregator об'єднує дані з Orders, Catalog та Reviews.

Приклад endpoint:

`GET /api/aggregator/orders/{id}`

Запити до сервісів виконуються паралельно. Якщо один із сервісів недоступний, Aggregator може повернути частковий результат із переліком помилок.

## Моніторинг і логування

Platform.ServiceDefaults забезпечує:
- структуроване логування через Serilog;
- JSON-формат логів;
- Correlation ID для відстеження запитів;
- OpenTelemetry для трасування та метрик;
- Health Checks: `/health` та `/alive`;
- Service Discovery;
- HTTP Resilience.

## Запуск проєкту

1. Встановити .NET 8 SDK.
2. Встановити Docker Desktop.
3. Налаштувати секретний параметр `sql-password` для AppHost.
4. Відкрити рішення `Platform.slnx`.
5. Запустити проєкт `Platform.AppHost`.

Aspire Dashboard відображатиме стан сервісів, їхні endpoints, логи та трасування.

## Структура проєкту

- `Platform.AppHost`
- `Platform.ServiceDefaults`
- `Platform.ApiGateway`
- `Platform.Aggregator`
- `Services/Orders`
- `Services/Catalog`
- `Services/Review`
