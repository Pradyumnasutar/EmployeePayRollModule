using System.Data;
using Microsoft.Data.SqlClient;

namespace PayrollApi.Data;

public class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("PayrollDb")
            ?? throw new InvalidOperationException("Connection string 'PayrollDb' is not configured.");
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
