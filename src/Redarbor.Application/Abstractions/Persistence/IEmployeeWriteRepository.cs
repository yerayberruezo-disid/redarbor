namespace Redarbor.Application.Abstractions.Persistence;

public interface IEmployeeWriteRepository
{
    Task<int> CreateEmployeeAsync(Employee employee, CancellationToken cancellationToken);
    Task<bool> UpdateEmployeeAsync(int id, Employee employee, CancellationToken cancellationToken);
    Task<bool> DeleteEmployeeAsync(int id, CancellationToken cancellationToken);
}
