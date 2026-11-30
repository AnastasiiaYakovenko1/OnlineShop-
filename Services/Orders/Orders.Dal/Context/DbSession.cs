
using System.Data;
using Microsoft.Data.SqlClient;

namespace Orders.Dal.Context;

public class DbSession : IDbSession
{
    public SqlConnection Connection { get; }

    public SqlTransaction? Transaction { get; private set; }

    public DbSession(IDbConnectionFactory connectionFactory)
    {
        Connection = connectionFactory.CreateConnection();
    }

    public async Task OpenAsync(
        CancellationToken cancellationToken = default)
    {
        if (Connection.State == ConnectionState.Closed)
        {
            await Connection.OpenAsync(cancellationToken);
        }
        else if (Connection.State != ConnectionState.Open)
        {
            throw new InvalidOperationException(
                "The database connection is not available.");
        }
    }

    public async Task BeginTransactionAsync(
        CancellationToken cancellationToken = default)
    {
        await OpenAsync(cancellationToken);

        if (Transaction is not null)
        {
            throw new InvalidOperationException(
                "A transaction is already active.");
        }

        Transaction = (SqlTransaction)
            await Connection.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitAsync(
        CancellationToken cancellationToken = default)
    {
        if (Transaction is null)
        {
            throw new InvalidOperationException(
                "No active transaction.");
        }

        var transaction = Transaction;
        Transaction = null;

        try
        {
            await transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await transaction.DisposeAsync();
        }
    }

    public async Task RollbackAsync(
        CancellationToken cancellationToken = default)
    {
        if (Transaction is null)
        {
            return;
        }

        var transaction = Transaction;
        Transaction = null;

        try
        {
            await transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await transaction.DisposeAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Transaction is not null)
        {
            var transaction = Transaction;
            Transaction = null;

            try
            {
                await transaction.RollbackAsync();
            }
            finally
            {
                await transaction.DisposeAsync();
            }
        }

        await Connection.DisposeAsync();
    }
}
