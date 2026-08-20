namespace Redarbor.Application.Employees.Commands.UpdateEmployee;

public record UpdateEmployeeCommand(int Id, UpdateEmployeeRequest Employee) : IRequest;

public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand>
{
    private readonly IEmployeeWriteRepository _employeeWriteRepository;

    public UpdateEmployeeCommandHandler(IEmployeeWriteRepository employeeWriteRepository)
    {
        _employeeWriteRepository = employeeWriteRepository;
    }

    public async Task<Unit> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var updated = await _employeeWriteRepository.UpdateEmployeeAsync(
            request.Id,
            EmployeeMappings.ToDomain(request.Employee),
            cancellationToken);

        if (!updated)
        {
            throw new EmployeeNotFoundException(request.Id);
        }

        return Unit.Value;
    }
}
