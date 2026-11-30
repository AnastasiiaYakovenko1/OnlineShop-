
using Microsoft.Data.SqlClient;

namespace Orders.Dal.Context;

public interface IDbConnectionFactory
{
    SqlConnection CreateConnection();
}
