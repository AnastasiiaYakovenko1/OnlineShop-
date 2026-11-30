using System.Linq.Expressions;
using OrdersEf.Domain.Entities;

namespace OrdersEf.Dal.Specifications;

public sealed class OrderSearchSpecification : ISpecification<Order>
{
    public Expression<Func<Order, bool>>? Criteria { get; }
    public Func<IQueryable<Order>, IQueryable<Order>>? QueryTransform { get; }

    public OrderSearchSpecification(int page, int pageSize, string? status, int? customerId, string sortBy, string sortDir)
    {
        Criteria = o => !o.IsDeleted &&
            (status == null || o.Status == status) &&
            (customerId == null || o.CustomerId == customerId);
        QueryTransform = query =>
        {
            query = (sortBy.ToLowerInvariant(), sortDir.ToLowerInvariant()) switch
            {
                ("date", "asc") => query.OrderBy(x => x.OrderDate),
                ("amount", "desc") => query.OrderByDescending(x => x.TotalAmount),
                ("amount", _) => query.OrderBy(x => x.TotalAmount),
                ("number", "desc") => query.OrderByDescending(x => x.OrderNumber),
                ("number", _) => query.OrderBy(x => x.OrderNumber),
                (_, "desc") => query.OrderByDescending(x => x.OrderDate),
                _ => query.OrderBy(x => x.OrderDate)
            };
            return query.Skip((page - 1) * pageSize).Take(pageSize);
        };
    }
}
