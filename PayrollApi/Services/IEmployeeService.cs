using PayrollApi.Models;

namespace PayrollApi.Services;

public interface IEmployeeService
{
    Task<IReadOnlyList<Employee>> GetAllEmployeesAsync();
}
