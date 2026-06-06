using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class PayrollService : IPayrollService
{
    private readonly IPayrollRepository _payrollRepository;

    public PayrollService(IPayrollRepository payrollRepository)
    {
        _payrollRepository = payrollRepository;
    }

    public async Task<PayrollRunSummary> RunPayrollAsync(RunPayrollRequest request)
    {
        ValidatePeriod(request.Month, request.Year);

        if (await _payrollRepository.ExistsForPeriodAsync(request.Month, request.Year))
        {
            throw new PayrollConflictException(
                $"Payroll run already exists for {request.Month}/{request.Year}. Finalized runs cannot be recreated.");
        }

        try
        {
            var runId = await _payrollRepository.RunPayrollAsync(request.Month, request.Year);
            var summary = await _payrollRepository.GetByPeriodAsync(request.Month, request.Year, page: 1, pageSize: int.MaxValue);

            if (summary is null)
            {
                throw new InvalidOperationException("Payroll run completed but summary could not be loaded.");
            }

            summary.PayrollRunId = runId;
            return summary;
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
        {
            throw new PayrollConflictException(ex.Message, ex);
        }
    }

    public async Task<PayrollRunSummary?> GetPayrollByPeriodAsync(int month, int year, int page, int pageSize)
    {
        ValidatePeriod(month, year);

        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 10 : Math.Min(pageSize, 100);

        return await _payrollRepository.GetByPeriodAsync(month, year, page, pageSize);
    }

    public Task<PayrollSlipDto?> GetPayslipAsync(int runId, int employeeId) =>
        _payrollRepository.GetSlipAsync(runId, employeeId);

    private static void ValidatePeriod(int month, int year)
    {
        if (month is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");
        }

        if (year is < 2000 or > 2100)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "Year must be between 2000 and 2100.");
        }
    }
}

public class PayrollConflictException : Exception
{
    public PayrollConflictException(string message) : base(message) { }
    public PayrollConflictException(string message, Exception innerException) : base(message, innerException) { }
}
