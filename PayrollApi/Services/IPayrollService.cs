using PayrollApi.Models;

namespace PayrollApi.Services;

public interface IPayrollService
{
    Task<PayrollRunSummary> RunPayrollAsync(RunPayrollRequest request);
    Task<PayrollRunSummary?> GetPayrollByPeriodAsync(int month, int year, int page, int pageSize);
    Task<PayrollSlipDto?> GetPayslipAsync(int runId, int employeeId);
}
