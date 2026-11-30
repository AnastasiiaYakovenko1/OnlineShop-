
using Dapper;
using Orders.Dal.Abstractions;
using Orders.Dal.Context;
using Orders.Domain.Entities;

namespace Orders.Dal.Repositories;

public class CustomerRepository
    : BaseDapperRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(IDbSession session)
        : base(session)
    {
    }

    public async Task<Customer?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.Customers
            WHERE CustomerId = @Id AND IsDeleted = 0;
            """;

        return await QuerySingleAsync(
            sql, new { Id = id }, cancellationToken);
    }

    public async Task<IEnumerable<Customer>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.Customers
            WHERE IsDeleted = 0
            ORDER BY CustomerId;
            """;

        return await QueryAsync(sql, cancellationToken: cancellationToken);
    }

    public async Task<Customer?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT *
            FROM dbo.Customers
            WHERE Email = @Email AND IsDeleted = 0;
            """;

        return await QuerySingleAsync(
            sql, new { Email = email }, cancellationToken);
    }

    public async Task AddAsync(
        Customer entity,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.Customers
                (FirstName, LastName, Email, Phone)
            VALUES
                (@FirstName, @LastName, @Email, @Phone);
            """;

        await ExecuteAsync(sql, entity, cancellationToken);
    }

    public async Task UpdateAsync(
        Customer entity,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Customers
            SET FirstName = @FirstName,
                LastName = @LastName,
                Email = @Email,
                Phone = @Phone,
                UpdatedAt = SYSUTCDATETIME()
            WHERE CustomerId = @CustomerId
              AND IsDeleted = 0;
            """;

        await ExecuteAsync(sql, entity, cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            UPDATE dbo.Customers
            SET IsDeleted = 1,
                UpdatedAt = SYSUTCDATETIME()
            WHERE CustomerId = @Id;
            """;

        await ExecuteAsync(sql, new { Id = id }, cancellationToken);
    }
}
