using Microsoft.AspNetCore.Mvc;
using PayrollApi.Models;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PayrollController : ControllerBase
{
    private readonly IPayrollService _payrollService;

    public PayrollController(IPayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    [HttpPost("run")]
    public async Task<IActionResult> RunPayroll([FromBody] RunPayrollRequest request)
    {
        if (request is null)
        {
            return BadRequest(new { message = "Request body is required." });
        }

        try
        {
            var summary = await _payrollService.RunPayrollAsync(request);
            return CreatedAtAction(
                nameof(GetByPeriod),
                new { month = request.Month, year = request.Year },
                summary);
        }
        catch (PayrollConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{month:int}/{year:int}")]
    public async Task<IActionResult> GetByPeriod(
        int month,
        int year,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var summary = await _payrollService.GetPayrollByPeriodAsync(month, year, page, pageSize);
            if (summary is null)
            {
                return NotFound(new { message = $"No payroll run found for {month}/{year}." });
            }

            var response = new PagedResult<PayrollLineItemDto>
            {
                Items = summary.Items,
                Page = page,
                PageSize = pageSize,
                TotalCount = summary.EmployeeCount
            };

            return Ok(new
            {
                summary.PayrollRunId,
                summary.Month,
                summary.Year,
                summary.RunDate,
                summary.EmployeeCount,
                summary.TotalNetPay,
                Pagination = new
                {
                    response.Page,
                    response.PageSize,
                    response.TotalCount,
                    response.TotalPages
                },
                Items = response.Items
            });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{runId:int}/slip/{employeeId:int}")]
    public async Task<IActionResult> GetPayslip(int runId, int employeeId)
    {
        var slip = await _payrollService.GetPayslipAsync(runId, employeeId);
        if (slip is null)
        {
            return NotFound(new { message = "Payslip not found for the given run and employee." });
        }

        return Ok(slip);
    }
}
