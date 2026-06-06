using Dapper;
using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public EmployeeRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync()
    {
        const string sql = """
            SELECT
                e.EmployeeId,
                e.Name,
                e.BasicSalary,
                e.DepartmentId,
                d.Name AS DepartmentName,
                e.IsActive
            FROM dbo.Employees e
            INNER JOIN dbo.Departments d ON d.DepartmentId = e.DepartmentId
            ORDER BY e.EmployeeId;
            """;

        using var connection = _connectionFactory.CreateConnection();
        var employees = await connection.QueryAsync<Employee>(sql);
        return employees.ToList();
    }
}
