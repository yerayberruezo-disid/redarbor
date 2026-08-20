namespace Redarbor.Application.Employees.Commands.CreateEmployee;

public record CreateEmployeeCommand(CreateEmployeeRequest Employee) : IRequest<EmployeeResponse>;

public class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, EmployeeResponse>
{
    private readonly IEmployeeWriteRepository _employeeWriteRepository;

    public CreateEmployeeCommandHandler(IEmployeeWriteRepository employeeWriteRepository)
    {
        _employeeWriteRepository = employeeWriteRepository;
    }

    public async Task<EmployeeResponse> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = EmployeeMappings.ToDomain(request.Employee);
        var id = await _employeeWriteRepository.CreateEmployeeAsync(employee, cancellationToken);
        employee.Id = id;
        return EmployeeMappings.ToResponse(employee);
    }
}
