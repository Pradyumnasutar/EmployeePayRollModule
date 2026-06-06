using System.Data;

namespace PayrollApi.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
