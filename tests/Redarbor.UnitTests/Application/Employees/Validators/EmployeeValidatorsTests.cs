namespace Redarbor.UnitTests.Application.Employees.Validators;

public class EmployeeValidatorsTests
{
    [Fact]
    public void CreateEmployeeValidator_rejects_missing_required_fields()
    {
        var validator = new CreateEmployeeRequestValidator();
        var request = new CreateEmployeeRequest();

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Select(error => error.PropertyName).Should().BeEquivalentTo(
            new[]
            {
                nameof(CreateEmployeeRequest.CompanyId),
                nameof(CreateEmployeeRequest.Email),
                nameof(CreateEmployeeRequest.Password),
                nameof(CreateEmployeeRequest.PortalId),
                nameof(CreateEmployeeRequest.RoleId),
                nameof(CreateEmployeeRequest.StatusId),
                nameof(CreateEmployeeRequest.Username)
            });
    }

    [Fact]
    public void CreateEmployeeValidator_rejects_invalid_email()
    {
        var validator = new CreateEmployeeRequestValidator();
        var request = new CreateEmployeeRequest
        {
            CompanyId = 1,
            Email = "not-an-email",
            Password = "test",
            PortalId = 1,
            RoleId = 1,
            StatusId = 1,
            Username = "test1"
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(error => error.PropertyName == nameof(CreateEmployeeRequest.Email));
    }
}
