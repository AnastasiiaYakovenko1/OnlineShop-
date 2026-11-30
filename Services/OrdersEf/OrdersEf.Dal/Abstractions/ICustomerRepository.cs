using OrdersEf.Domain.Entities;
namespace OrdersEf.Dal.Abstractions;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<Customer?> GetWithOrdersExplicitAsync(int id, CancellationToken ct = default);
}
