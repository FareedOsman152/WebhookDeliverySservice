using Microsoft.Data.SqlClient;

namespace Persistence;

public interface ISqlConnectionFactory
{
    SqlConnection Create();
}

public class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    public SqlConnection Create() => new(connectionString);
}
