namespace Redarbor.UnitTests.Application.Employees.Commands;

public class EmployeeCommandHandlersTests
{
    [Fact]
    public async Task CreateEmployee_returns_created_employee()
    {
        var request = CreateRequest();

        var repository = new Mock<IEmployeeWriteRepository>();
        repository
            .Setup(x => x.CreateEmployeeAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(15);

        var handler = new CreateEmployeeCommandHandler(repository.Object);

        var result = await handler.Handle(new CreateEmployeeCommand(request), CancellationToken.None);

        result.Id.Should().Be(15);
        result.Username.Should().Be(request.Username);
        result.Email.Should().Be(request.Email);
    }

    [Fact]
    public async Task UpdateEmployee_completes_when_employee_exists()
    {
        var repository = new Mock<IEmployeeWriteRepository>();
        repository
            .Setup(x => x.UpdateEmployeeAsync(3, It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new UpdateEmployeeCommandHandler(repository.Object);

        var result = await handler.Handle(new UpdateEmployeeCommand(3, CreateUpdateRequest()), CancellationToken.None);

        result.Should().Be(Unit.Value);
    }

    [Fact]
    public async Task UpdateEmployee_throws_when_employee_does_not_exist()
    {
        var repository = new Mock<IEmployeeWriteRepository>();
        repository
            .Setup(x => x.UpdateEmployeeAsync(3, It.IsAny<Employee>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new UpdateEmployeeCommandHandler(repository.Object);

        var action = () => handler.Handle(new UpdateEmployeeCommand(3, CreateUpdateRequest()), CancellationToken.None);

        await action.Should().ThrowAsync<EmployeeNotFoundException>();
    }

    [Fact]
    public async Task DeleteEmployee_completes_when_employee_exists()
    {
        var repository = new Mock<IEmployeeWriteRepository>();
        repository
            .Setup(x => x.DeleteEmployeeAsync(4, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new DeleteEmployeeCommandHandler(repository.Object);

        var result = await handler.Handle(new DeleteEmployeeCommand(4), CancellationToken.None);

        result.Should().Be(Unit.Value);
    }

    [Fact]
    public async Task DeleteEmployee_throws_when_employee_does_not_exist()
    {
        var repository = new Mock<IEmployeeWriteRepository>();
        repository
            .Setup(x => x.DeleteEmployeeAsync(4, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new DeleteEmployeeCommandHandler(repository.Object);

        var action = () => handler.Handle(new DeleteEmployeeCommand(4), CancellationToken.None);

        await action.Should().ThrowAsync<EmployeeNotFoundException>();
    }

    private static Employee CreateEmployee(int id, string username) =>
        new()
        {
            Id = id,
            CompanyId = 1,
            CreatedOn = new DateTime(2000, 1, 1),
            DeletedOn = new DateTime(2000, 1, 1),
            Email = $"{username}@test.test.tmp",
            Fax = "000.000.000",
            Name = username,
            Lastlogin = new DateTime(2000, 1, 1),
            Password = "test",
            PortalId = 1,
            RoleId = 1,
            StatusId = 1,
            Telephone = "000.000.000",
            UpdatedOn = new DateTime(2000, 1, 1),
            Username = username
        };

    private static CreateEmployeeRequest CreateRequest() =>
        new()
        {
            CompanyId = 1,
            CreatedOn = new DateTime(2000, 1, 1),
            DeletedOn = new DateTime(2000, 1, 1),
            Email = "test1@test.test.tmp",
            Fax = "000.000.000",
            Name = "test1",
            Lastlogin = new DateTime(2000, 1, 1),
            Password = "test",
            PortalId = 1,
            RoleId = 1,
            StatusId = 1,
            Telephone = "000.000.000",
            UpdatedOn = new DateTime(2000, 1, 1),
            Username = "test1"
        };

    private static UpdateEmployeeRequest CreateUpdateRequest() =>
        new()
        {
            CompanyId = 1,
            CreatedOn = new DateTime(2000, 1, 1),
            DeletedOn = new DateTime(2000, 1, 1),
            Email = "test1@test.test.tmp",
            Fax = "000.000.000",
            Name = "test1",
            Lastlogin = new DateTime(2000, 1, 1),
            Password = "test",
            PortalId = 1,
            RoleId = 1,
            StatusId = 1,
            Telephone = "000.000.000",
            UpdatedOn = new DateTime(2000, 1, 1),
            Username = "test1updated"
        };
}
