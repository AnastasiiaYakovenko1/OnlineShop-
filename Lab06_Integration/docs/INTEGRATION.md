# Інтеграція ЛР №06 у OnlineShop (ЛР №05)

## 1. AppHost + Redis

1. Додайте пакет у `Platform.AppHost.csproj`:
   ```xml
   <PackageReference Include="Aspire.Hosting.Redis" Version="8.2.2" />
   ```
2. Замініть `Platform.AppHost/Program.cs` файлом `AppHost/Program.cs` із цього пакета.
3. Перевірте назви `Projects.Orders_Api`, `Projects.Catalog_Api`, `Projects.Reviews_WebApi` проти фактичних project references у вашому AppHost. У наданому ZIP ЛР05 була назва `Reviews_WebApi`, хоча попередні нотатки могли містити `Review_WebApi`.

## 2. NuGet пакети

В API-проєкти додайте:
```xml
<PackageReference Include="Grpc.AspNetCore" Version="2.65.0" />
<PackageReference Include="Microsoft.Extensions.Caching.Memory" Version="8.0.1" />
<PackageReference Include="Aspire.StackExchange.Redis.DistributedCaching" Version="8.2.2" />
```
У Aggregator:
```xml
<PackageReference Include="Grpc.Net.ClientFactory" Version="2.65.0" />
<PackageReference Include="Google.Protobuf" Version="3.28.2" />
<PackageReference Include="Grpc.Tools" Version="2.65.0" PrivateAssets="All" />
<PackageReference Include="Aspire.StackExchange.Redis.DistributedCaching" Version="8.2.2" />
```
Якщо у вашому рішенні зафіксовані інші patch-версії .NET 8 / gRPC, використайте єдині сумісні версії в усіх проєктах.

## 3. Додайте proto

У кожному сервісі створіть `Protos` і скопіюйте відповідний контракт:
- `Contracts/orders.proto` → `Services/Orders/Orders.Api/Protos/orders.proto`
- `Contracts/catalog.proto` → `Services/Catalog/Catalog.Api/Protos/catalog.proto`
- `Contracts/reviews.proto` → `Services/Reviews/Reviews.WebApi/Protos/reviews.proto`

У серверних csproj:
```xml
<ItemGroup>
  <Protobuf Include="Protos\*.proto" GrpcServices="Server" />
</ItemGroup>
```
У `Platform.Aggregator.csproj`:
```xml
<ItemGroup>
  <Protobuf Include="..\..\Services\Orders\Orders.Api\Protos\orders.proto" GrpcServices="Client" />
  <Protobuf Include="..\..\Services\Catalog\Catalog.Api\Protos\catalog.proto" GrpcServices="Client" />
  <Protobuf Include="..\..\Services\Reviews\Reviews.WebApi\Protos\reviews.proto" GrpcServices="Client" />
</ItemGroup>
```
Шляхи до Reviews треба звірити з реальним репозиторієм. У ZIP ЛР05 `AppHost.csproj` посилався на `Services/Reviews/Reviews.WebApi`, але попередня структура користувача могла називатися `Services/Review/Review.WebApi`.

## 4. Серверна реєстрація gRPC

У `Program.cs` кожного API:
```csharp
builder.Services.AddGrpc();
```
Після `var app = builder.Build();`:
```csharp
app.MapGrpcService<OrdersGrpcService>(); // у Orders API
```
Для Catalog використайте `CatalogGrpcService`, для Reviews — `ReviewsGrpcService`.
Додайте `using` відповідного namespace.

У шаблонах `ServiceTemplates` позначено місця TODO. Їх потрібно зв'язати з реальними BLL/query handler і DTO ЛР02–04. Не залишайте шаблонні `NotFound/Unimplemented` у фінальній здачі.

## 5. Redis у сервісах

У кожному API, який використовує Redis:
```csharp
builder.AddServiceDefaults();
builder.AddRedisDistributedCache("redis");
```
Пакет `Aspire.StackExchange.Redis.DistributedCaching` має бути встановлений. Для Catalog також:
```csharp
builder.Services.AddCatalogCaching();
```
Далі у вашому ProductService/controller застосуйте `CatalogCache`:
- ключ: `catalog:product:{id}`;
- спочатку L1, потім Redis L2, потім SQL;
- після створення/оновлення/видалення продукту видаляйте відповідний ключ через `RemoveAsync`;
- після зміни продукту не повертайте стару копію з кешу.

## 6. gRPC клієнти в Aggregator

Після `builder.AddServiceDefaults()` зареєструйте:
```csharp
builder.Services.AddGrpcClient<OnlineShop.Grpc.Orders.OrdersGrpc.OrdersGrpcClient>(
    o => o.Address = new Uri("https://orders-api"));
builder.Services.AddGrpcClient<OnlineShop.Grpc.Catalog.CatalogGrpc.CatalogGrpcClient>(
    o => o.Address = new Uri("https://catalog-api"));
builder.Services.AddGrpcClient<OnlineShop.Grpc.Reviews.ReviewsGrpc.ReviewsGrpcClient>(
    o => o.Address = new Uri("https://reviews-api"));
```
Для Aspire service discovery використовуйте адреси сервісів з узгодженою схемою HTTP/2; якщо HTTPS endpoint не налаштований, явно налаштуйте HTTP/2 endpoint і перевірте його в Dashboard. Не припускайте, що звичайний HTTP/1.1 endpoint автоматично прийме gRPC.

## 7. Redis кеш Aggregator

Скопіюйте `Aggregator/Caching/AggregateCache.cs` у Aggregator. У `Program.cs` зареєструйте `AggregateCache` як Singleton або Scoped та `IDistributedCache` через `builder.AddRedisDistributedCache("redis")` (або `AddLab06Infrastructure` із Registration.cs, якщо конфігурація виконується вручну).

Перед збиранням відповіді:
```csharp
var cacheKey = $"aggregator:order:{id}:full";
var cached = await aggregateCache.GetAsync<FullOrderDto>(cacheKey, cancellationToken);
if (cached is not null) return Results.Ok(cached);
```
Після успішного збирання:
```csharp
if (failures.Count == 0)
    await aggregateCache.SetCompleteAsync(cacheKey, result, cancellationToken);
```
Не кешуйте часткові відповіді. TTL у прикладі — 45 секунд.

## 8. Кореляція та логування

Передавайте `X-Correlation-Id` у gRPC Metadata на клієнті та зчитуйте його на сервері. Для кожного виклику логувати метод, peer, статус і тривалість. Не записуйте персональні дані/токени в логи. Додайте OTel gRPC instrumentation/ActivitySource за можливості вашої версії пакетів.

## 9. Перевірка

- Aspire Dashboard показує SQL, MongoDB, Redis, три API, Aggregator, Gateway.
- У Redis видно ключі `OnlineShop:aggregator:order:{id}:full` (для повної відповіді) та `catalog:product:{id}`.
- Повторний GET Aggregator має повертати кешовану відповідь до завершення TTL.
- Зміна/видалення товару інвалідує L1 і L2.
- Зупинка Redis не повинна зупиняти читання з БД; у логах має бути warning.
- Зупинка одного downstream сервісу дає часткову відповідь Aggregator, яка не записується в Redis.
- Перевірте `X-Correlation-Id` у HTTP і gRPC логах.

## 10. Побудова

З кореня рішення:
```powershell
dotnet restore
dotnet build
dotnet run --project .\Platform.AppHost\Platform.AppHost.csproj
```
Якщо `dotnet build` падає, спочатку виправте project paths, `Projects.*` типи, DTO mapping у gRPC шаблонах і конфігурацію HTTP/2. Цей пакет не містить вихідних проєктів ЛР02–04, тому без них повну збірку підтвердити неможливо.
