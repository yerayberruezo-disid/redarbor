namespace Redarbor.Application.Employees.Queries.GetEmployees;

public record GetEmployeesQuery : IRequest<IReadOnlyCollection<EmployeeResponse>>;

public class GetEmployeesQueryHandler : IRequestHandler<GetEmployeesQuery, IReadOnlyCollection<EmployeeResponse>>
{
    private readonly IEmployeeReadRepository _employeeReadRepository;

    public GetEmployeesQueryHandler(IEmployeeReadRepository employeeReadRepository)
    {
        _employeeReadRepository = employeeReadRepository;
    }

    public async Task<IReadOnlyCollection<EmployeeResponse>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var employees = await _employeeReadRepository.GetEmployeesAsync(cancellationToken);
        return employees.Select(EmployeeMappings.ToResponse).ToArray();
    }
}
