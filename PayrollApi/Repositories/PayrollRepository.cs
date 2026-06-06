using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class PayrollRepository : IPayrollRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PayrollRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> ExistsForPeriodAsync(int month, int year)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.PayrollRuns
            WHERE [Month] = @Month AND [Year] = @Year;
            """;

        using var connection = _connectionFactory.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Month = month, Year = year });
        return count > 0;
    }

    public async Task<int> RunPayrollAsync(int month, int year)
    {
        using var connection = _connectionFactory.CreateConnection();
        var parameters = new DynamicParameters();
        parameters.Add("@Month", month);
        parameters.Add("@Year", year);
        parameters.Add("@PayrollRunId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        try
        {
            await connection.ExecuteAsync(
                "dbo.usp_RunPayroll",
                parameters,
                commandType: CommandType.StoredProcedure);
        }
        catch (SqlException ex) when (ex.Number is 50000 or 51000)
        {
            throw new InvalidOperationException(ex.Message, ex);
        }

        return parameters.Get<int>("@PayrollRunId");
    }

    public async Task<PayrollRunSummary?> GetByPeriodAsync(int month, int year, int page, int pageSize)
    {
        const string runSql = """
            SELECT PayrollRunId, [Month], [Year], RunDate
            FROM dbo.PayrollRuns
            WHERE [Month] = @Month AND [Year] = @Year;
            """;

        const string countSql = """
            SELECT COUNT(1)
            FROM dbo.PayrollLineItems pli
            INNER JOIN dbo.PayrollRuns pr ON pr.PayrollRunId = pli.PayrollRunId
            WHERE pr.[Month] = @Month AND pr.[Year] = @Year;
            """;

        const string itemsSql = """
            SELECT
                pli.EmployeeId,
                e.Name,
                pli.BasicSalary,
                pli.WorkingDays,
                pli.DaysPresent,
                pli.GrossPay,
                pli.PFDeduction,
                pli.ProfessionalTax,
                pli.NetPay
            FROM dbo.PayrollLineItems pli
            INNER JOIN dbo.PayrollRuns pr ON pr.PayrollRunId = pli.PayrollRunId
            INNER JOIN dbo.Employees e ON e.EmployeeId = pli.EmployeeId
            WHERE pr.[Month] = @Month AND pr.[Year] = @Year
            ORDER BY pli.EmployeeId
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        const string totalsSql = """
            SELECT ISNULL(SUM(pli.NetPay), 0)
            FROM dbo.PayrollLineItems pli
            INNER JOIN dbo.PayrollRuns pr ON pr.PayrollRunId = pli.PayrollRunId
            WHERE pr.[Month] = @Month AND pr.[Year] = @Year;
            """;

        using var connection = _connectionFactory.CreateConnection();

        var run = await connection.QuerySingleOrDefaultAsync<PayrollRunSummary>(runSql, new { Month = month, Year = year });
        if (run is null)
        {
            return null;
        }

        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, new { Month = month, Year = year });
        var offset = (page - 1) * pageSize;

        var items = await connection.QueryAsync<PayrollLineItemDto>(
            itemsSql,
            new { Month = month, Year = year, Offset = offset, PageSize = pageSize });

        run.EmployeeCount = totalCount;
        run.TotalNetPay = await connection.ExecuteScalarAsync<decimal>(totalsSql, new { Month = month, Year = year });
        run.Items = items.ToList();

        return run;
    }

    public async Task<PayrollSlipDto?> GetSlipAsync(int runId, int employeeId)
    {
        const string sql = """
            SELECT
                pr.PayrollRunId,
                pr.[Month],
                pr.[Year],
                pr.RunDate,
                pli.EmployeeId,
                e.Name,
                d.Name AS DepartmentName,
                pli.BasicSalary,
                pli.WorkingDays,
                pli.DaysPresent,
                pli.GrossPay,
                pli.PFDeduction,
                pli.ProfessionalTax,
                pli.NetPay
            FROM dbo.PayrollLineItems pli
            INNER JOIN dbo.PayrollRuns pr ON pr.PayrollRunId = pli.PayrollRunId
            INNER JOIN dbo.Employees e ON e.EmployeeId = pli.EmployeeId
            INNER JOIN dbo.Departments d ON d.DepartmentId = e.DepartmentId
            WHERE pr.PayrollRunId = @RunId AND pli.EmployeeId = @EmployeeId;
            """;

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<PayrollSlipDto>(
            sql,
            new { RunId = runId, EmployeeId = employeeId });
    }
}
