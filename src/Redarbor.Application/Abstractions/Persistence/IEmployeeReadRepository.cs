namespace Redarbor.Application.Abstractions.Persistence;

public interface IEmployeeReadRepository
{
    Task<IReadOnlyCollection<Employee>> GetEmployeesAsync(CancellationToken cancellationToken);
    Task<Employee?> GetEmployeeByIdAsync(int id, CancellationToken cancellationToken);
}
