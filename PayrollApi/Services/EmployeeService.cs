using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public Task<IReadOnlyList<Employee>> GetAllEmployeesAsync() =>
        _employeeRepository.GetAllAsync();
}
