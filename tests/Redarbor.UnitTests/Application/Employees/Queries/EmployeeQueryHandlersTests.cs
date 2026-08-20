namespace Redarbor.UnitTests.Application.Employees.Queries;

public class EmployeeQueryHandlersTests
{
    [Fact]
    public async Task GetEmployees_returns_employees()
    {
        var employees = new[]
        {
            CreateEmployee(1, "user1"),
            CreateEmployee(2, "user2")
        };

        var repository = new Mock<IEmployeeReadRepository>();
        repository
            .Setup(x => x.GetEmployeesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(employees);

        var handler = new GetEmployeesQueryHandler(repository.Object);

        var result = await handler.Handle(new GetEmployeesQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Select(x => x.Id).Should().BeEquivalentTo(new[] { 1, 2 });
    }

    [Fact]
    public async Task GetEmployeeById_returns_employee_when_it_exists()
    {
        var employee = CreateEmployee(7, "existing");

        var repository = new Mock<IEmployeeReadRepository>();
        repository
            .Setup(x => x.GetEmployeeByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var handler = new GetEmployeeByIdQueryHandler(repository.Object);

        var result = await handler.Handle(new GetEmployeeByIdQuery(7), CancellationToken.None);

        result.Id.Should().Be(7);
        result.Username.Should().Be("existing");
    }

    [Fact]
    public async Task GetEmployeeById_throws_when_employee_does_not_exist()
    {
        var repository = new Mock<IEmployeeReadRepository>();
        repository
            .Setup(x => x.GetEmployeeByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Employee?)null);

        var handler = new GetEmployeeByIdQueryHandler(repository.Object);

        var action = () => handler.Handle(new GetEmployeeByIdQuery(99), CancellationToken.None);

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
}
