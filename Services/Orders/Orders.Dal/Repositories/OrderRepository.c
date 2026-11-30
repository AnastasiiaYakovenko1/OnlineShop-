
using System.Data;
using Dapper;
using Orders.Dal.Abstractions;
using Orders.Dal.Context;
using Orders.Domain.Entities;

namespace Orders.Dal.Repositories;

public class OrderRepository
    : BaseDapperRepository<Order>, IOrderRepository
{
    public OrderRepository(IDbSession session)
        : base(session)
    {
    }

    public async Task<Order?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.Orders
            WHERE OrderId = @Id AND IsDeleted = 0;
            """;

        return await QuerySingleAsync(
            sql, new { Id = id }, cancellationToken);
    }

    public async Task<IEnumerable<Order>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.Orders
            WHERE IsDeleted = 0
            ORDER BY OrderDate DESC;
            """;

        return await QueryAsync(
            sql, cancellationToken: cancellationToken);
    }

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.Orders
            WHERE CustomerId = @CustomerId
              AND IsDeleted = 0
            ORDER BY OrderDate DESC;
            """;

        return await QueryAsync(
            sql, new { CustomerId = customerId }, cancellationToken);
    }

    public async Task AddAsync(
        Order entity,
        CancellationToken cancellationToken = default)
    {
        await Session.OpenAsync(cancellationToken);

        var parameters = new DynamicParameters();

        parameters.Add("@OrderNumber", entity.OrderNumber);
        parameters.Add("@CustomerId", entity.CustomerId);
        parameters.Add("@TotalAmount", entity.TotalAmount);

        parameters.Add(
            "@OrderId",
            dbType: DbType.Int32,
            direction: ParameterDirection.Output);

        var command = new CommandDefinition(
            "dbo.CreateOrder",
            parameters,
            Transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        await Connection.ExecuteAsync(command);

        entity.OrderId = parameters.Get<int>("@OrderId");
    }

    public async Task UpdateAsync(
        Order entity,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Orders
            SET OrderNumber = @OrderNumber,
                CustomerId = @CustomerId,
                PromotionId = @PromotionId,
                Status = @Status,
                TotalAmount = @TotalAmount,
                UpdatedAt = SYSUTCDATETIME()
            WHERE OrderId = @OrderId
              AND IsDeleted = 0;
            """;

        await ExecuteAsync(sql, entity, cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Orders
            SET IsDeleted = 1,
                UpdatedAt = SYSUTCDATETIME()
            WHERE OrderId = @Id;
            """;

        await ExecuteAsync(sql, new { Id = id }, cancellationToken);
    }

    public async Task ChangeStatusAsync(
        int orderId,
        string newStatus,
        string? comment = null,
        CancellationToken cancellationToken = default)
    {
        await Session.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            "dbo.ChangeOrderStatus",
            new
            {
                OrderId = orderId,
                NewStatus = newStatus,
                Comment = comment
            },
            Transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        await Connection.ExecuteAsync(command);
    }
}
