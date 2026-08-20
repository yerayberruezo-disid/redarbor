namespace Redarbor.Infrastructure.Persistence.EntityFramework.Repositories;

public class EmployeeReadRepository : IEmployeeReadRepository
{
    private readonly RedarborDbContext _dbContext;

    public EmployeeReadRepository(RedarborDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyCollection<Employee>> GetEmployeesAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Employees
            .AsNoTracking()
            .OrderBy(employee => employee.Id)
            .ToArrayAsync(cancellationToken);
    }

    public Task<Employee?> GetEmployeeByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.Employees
            .AsNoTracking()
            .SingleOrDefaultAsync(employee => employee.Id == id, cancellationToken);
    }
}
