# OnlineShop — Практичне заняття №06

## Що реалізовано в цьому пакеті

Пакет є **доповненням до ЛР №05** і містить:
- конфігурацію Redis у .NET Aspire;
- контракти `.proto` для Orders, Catalog та Reviews;
- приклад Redis-кешування агрегованої відповіді (TTL 45 секунд; кешується лише повна відповідь);
- шаблон двошарового кешування Catalog (IMemoryCache L1 + IDistributedCache/Redis L2);
- шаблони gRPC-серверів та реєстрації gRPC-клієнтів;
- покрокову інструкцію інтеграції, перевірки та підготовки звіту.

> Важливо: наданий ZIP ЛР №05 містив Platform-проєкти й документацію інтеграції, але не містив вихідних кодів `Services/Orders`, `Services/Catalog`, `Services/Reviews`, а також повного `Platform.slnx`. Тому сервісні шаблони тут не видаються за готові інтегровані реалізації. Їх потрібно вставити у відповідні проєкти ЛР №02–04 та звірити DTO/методи з їхнім кодом.

## Структура
- `AppHost/Program.cs` — повна версія Program.cs AppHost із Redis.
- `AppHost/Platform.AppHost.csproj.snippet` — пакет Redis для AppHost.
- `Contracts/*.proto` — контракти трьох сервісів.
- `Aggregator/` — реєстрація Redis/gRPC клієнтів і кеш-асистент.
- `ServiceTemplates/` — приклади gRPC endpoint-ів та L1/L2 кешування.
- `docs/INTEGRATION.md` — точні кроки інтеграції.
- `docs/REPORT.md` — шаблон звіту й таблиця вимірювань (без вигаданих результатів).

## Порядок інтеграції
1. Розпакуйте `OnlineShop_Lab06.zip`.
2. Скопіюйте вміст `AppHost/Program.cs` у `Platform.AppHost/Program.cs`, звіривши Project IDs із вашим AppHost.
3. Додайте `Aspire.Hosting.Redis` 8.2.2 у AppHost.
4. Додайте Redis і gRPC пакети у відповідні API-проєкти, а `.proto` контракти — у папки `Protos`.
5. Застосуйте інструкції `docs/INTEGRATION.md`.
6. Запустіть Docker Desktop, задайте SQL secret і виконайте `dotnet run --project Platform.AppHost`.
7. Перевірте Redis, gRPC, кешування та часткову відмову. Зробіть власні скриншоти для звіту.

Деталі, команди та приклади — у `docs/INTEGRATION.md`.
