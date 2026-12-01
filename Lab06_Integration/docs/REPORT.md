# Звіт — Практичне заняття №06

## Тема
Комунікація мікросервісів за допомогою gRPC та кешування даних у Redis.

## Мета
Реалізувати міжсервісну взаємодію через gRPC, застосувати розподілений кеш Redis та локальний кеш пам'яті для зменшення затримки повторних запитів, зберігаючи кореляцію й спостережуваність.

## Архітектура
- Orders — SQL Server, gRPC endpoint `OrdersGrpc.GetOrder`.
- Catalog — SQL Server/EF Core, gRPC endpoint `CatalogGrpc.GetProduct`, кеш L1 IMemoryCache + L2 Redis.
- Reviews — MongoDB, gRPC endpoint `ReviewsGrpc.GetReviewsByProduct`.
- Aggregator — gRPC clients, паралельні запити, Redis cache для повної агрегованої відповіді.
- Aspire AppHost — Redis + SQL Server + MongoDB + мікросервіси.

## Політика кешування

| Дані | Ключ | Рівень | TTL | Інвалідація |
|---|---|---|---|---|
| Продукт | `catalog:product:{id}` | L1 memory | sliding 5 хв, absolute 1 год | POST/PUT/DELETE |
| Продукт | `catalog:product:{id}` | L2 Redis | 30 хв | POST/PUT/DELETE |
| Агреговане замовлення | `aggregator:order:{id}:full` | Redis | 45 сек | TTL; за потреби подія зміни замовлення |

## Вимірювання продуктивності

Заповнити після реального запуску. Не підставляти вигадані числа.

| Сценарій | Запуск 1, мс | Запуск 2, мс | Примітка |
|---|---:|---:|---|
| Catalog без кешу (холодний запит) | ____ | ____ | Очистити L1/L2 перед тестом |
| Catalog з L1 | ____ | ____ | Повторити запит у тому самому процесі |
| Catalog з L2 | ____ | ____ | Очистити L1, залишити Redis |
| Aggregator без кешу | ____ | ____ | Видалити Redis key |
| Aggregator з Redis | ____ | ____ | Повторити запит до завершення TTL |

## Скріншоти
1. Aspire Dashboard із Redis та всіма сервісами.
2. Swagger/HTTP клієнт із успішним викликом Aggregator.
3. Логи gRPC з методом, статусом і CorrelationId.
4. Redis keys/TTL.
5. Cache hit/miss для L1/L2.
6. Поведінка при вимкненому Redis або downstream сервісі.

## Висновок
Після інтеграції та вимірювань описати, як gRPC скоротив накладні витрати порівняно з HTTP/JSON у конкретному тесті, як L1/L2 кеш вплинув на час відповіді та як система поводиться при недоступності Redis. Висновок заповнюється на основі власних результатів запуску.
