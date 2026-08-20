namespace Redarbor.Application.Employees.Commands.DeleteEmployee;

public record DeleteEmployeeCommand(int Id) : IRequest;

public class DeleteEmployeeCommandHandler : IRequestHandler<DeleteEmployeeCommand>
{
    private readonly IEmployeeWriteRepository _employeeWriteRepository;

    public DeleteEmployeeCommandHandler(IEmployeeWriteRepository employeeWriteRepository)
    {
        _employeeWriteRepository = employeeWriteRepository;
    }

    public async Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var deleted = await _employeeWriteRepository.DeleteEmployeeAsync(request.Id, cancellationToken);

        if (!deleted)
        {
            throw new EmployeeNotFoundException(request.Id);
        }

        return Unit.Value;
    }
}
