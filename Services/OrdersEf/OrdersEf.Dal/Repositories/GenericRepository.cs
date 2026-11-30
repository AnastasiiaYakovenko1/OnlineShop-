using Microsoft.EntityFrameworkCore;
using OrdersEf.Dal.Abstractions;
using OrdersEf.Dal.Data;

namespace OrdersEf.Dal.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> Set;
    public GenericRepository(AppDbContext context) { Context = context; Set = context.Set<T>(); }

    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        => await Set.FindAsync(new object[] { id }, ct);

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
        => await Set.AsNoTracking().ToListAsync(ct);

    public virtual async Task AddAsync(T entity, CancellationToken ct = default)
        => await Set.AddAsync(entity, ct);

    public virtual void Update(T entity) => Set.Update(entity);
    public virtual void Delete(T entity) => Set.Remove(entity);
}
