
using Orders.Domain.Entities;

namespace Orders.Dal.Abstractions;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);
}
