using PayrollApi.Models;

namespace PayrollApi.Repositories;

public interface IPayrollRepository
{
    Task<bool> ExistsForPeriodAsync(int month, int year);
    Task<int> RunPayrollAsync(int month, int year);
    Task<PayrollRunSummary?> GetByPeriodAsync(int month, int year, int page, int pageSize);
    Task<PayrollSlipDto?> GetSlipAsync(int runId, int employeeId);
}
