FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Services/OrdersEf/OrdersEf.Api/OrdersEf.Api.csproj", "Services/OrdersEf/OrdersEf.Api/"]
COPY ["Services/OrdersEf/OrdersEf.Bll/OrdersEf.Bll.csproj", "Services/OrdersEf/OrdersEf.Bll/"]
COPY ["Services/OrdersEf/OrdersEf.Dal/OrdersEf.Dal.csproj", "Services/OrdersEf/OrdersEf.Dal/"]
COPY ["Services/OrdersEf/OrdersEf.Domain/OrdersEf.Domain.csproj", "Services/OrdersEf/OrdersEf.Domain/"]
RUN dotnet restore "Services/OrdersEf/OrdersEf.Api/OrdersEf.Api.csproj"
COPY . .
WORKDIR "/src/Services/OrdersEf/OrdersEf.Api"
RUN dotnet publish "OrdersEf.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrdersEf.Api.dll"]
