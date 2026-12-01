using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Orders.Dal.Context;

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("ordersdb")
            ?? configuration.GetConnectionString("OrdersDatabase")
            ?? throw new InvalidOperationException(
                "Connection string 'ordersdb' or 'OrdersDatabase' was not found.");
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}