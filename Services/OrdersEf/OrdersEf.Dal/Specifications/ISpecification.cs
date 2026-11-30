using System.Linq.Expressions;

namespace OrdersEf.Dal.Specifications;

public interface ISpecification<T>
{
    Expression<Func<T, bool>>? Criteria { get; }
    Func<IQueryable<T>, IQueryable<T>>? QueryTransform { get; }
}
