
using Dapper;
using Orders.Dal.Context;
using System.Data;

namespace Orders.Dal.Repositories;

public abstract class BaseDapperRepository<T> where T : class
{
    protected readonly IDbSession Session;

    protected IDbConnection Connection => Session.Connection;

    protected IDbTransaction? Transaction => Session.Transaction;

    protected BaseDapperRepository(IDbSession session)
    {
        Session = session;
    }

    protected async Task<T?> QuerySingleAsync(
        string sql,
        object? parameters = null,
        CancellationToken cancellationToken = default)
    {
        await Session.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            sql,
            parameters,
            Transaction,
            cancellationToken: cancellationToken);

        return await Connection.QuerySingleOrDefaultAsync<T>(command);
    }

    protected async Task<IEnumerable<T>> QueryAsync(
        string sql,
        object? parameters = null,
        CancellationToken cancellationToken = default)
    {
        await Session.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            sql,
            parameters,
            Transaction,
            cancellationToken: cancellationToken);

        return await Connection.QueryAsync<T>(command);
    }

    protected async Task<int> ExecuteAsync(
        string sql,
        object? parameters = null,
        CancellationToken cancellationToken = default)
    {
        await Session.OpenAsync(cancellationToken);

        var command = new CommandDefinition(
            sql,
            parameters,
            Transaction,
            cancellationToken: cancellationToken);

        return await Connection.ExecuteAsync(command);
    }
}
