using Microsoft.EntityFrameworkCore;
using OrdersEf.Dal.Abstractions;
using OrdersEf.Dal.Data;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Repositories;

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context) { }

    // Explicit Loading: customer first, related orders in a second SQL query on demand.
    public async Task<Customer?> GetWithOrdersExplicitAsync(int id, CancellationToken ct = default)
    {
        var customer = await Set.FirstOrDefaultAsync(c => c.CustomerId == id, ct);
        if (customer is null) return null;
        await Context.Entry(customer).Collection(c => c.Orders).Query()
            .Where(o => !o.IsDeleted).OrderByDescending(o => o.OrderDate).LoadAsync(ct);
        return customer;
    }
}
