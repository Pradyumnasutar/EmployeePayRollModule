using PayrollApi.Models;

namespace PayrollApi.Repositories;

public interface IEmployeeRepository
{
    Task<IReadOnlyList<Employee>> GetAllAsync();
}
