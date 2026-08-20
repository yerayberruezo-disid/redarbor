namespace Redarbor.Application.Employees.Queries.GetEmployeeById;

public record GetEmployeeByIdQuery(int Id) : IRequest<EmployeeResponse>;

public class GetEmployeeByIdQueryHandler : IRequestHandler<GetEmployeeByIdQuery, EmployeeResponse>
{
    private readonly IEmployeeReadRepository _employeeReadRepository;

    public GetEmployeeByIdQueryHandler(IEmployeeReadRepository employeeReadRepository)
    {
        _employeeReadRepository = employeeReadRepository;
    }

    public async Task<EmployeeResponse> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        var employee = await _employeeReadRepository.GetEmployeeByIdAsync(request.Id, cancellationToken);

        if (employee is null)
        {
            throw new EmployeeNotFoundException(request.Id);
        }

        return EmployeeMappings.ToResponse(employee);
    }
}
