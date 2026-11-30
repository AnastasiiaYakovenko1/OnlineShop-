
using Microsoft.Data.SqlClient;

namespace Orders.Dal.Context;

public interface IDbSession : IAsyncDisposable
{
    SqlConnection Connection { get; }

    SqlTransaction? Transaction { get; }

    Task OpenAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitAsync(CancellationToken cancellationToken = default);

    Task RollbackAsync(CancellationToken cancellationToken = default);
}
