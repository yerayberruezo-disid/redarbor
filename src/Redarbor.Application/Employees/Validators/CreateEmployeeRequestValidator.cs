namespace Redarbor.Application.Employees.Validators;

public class CreateEmployeeRequestValidator : AbstractValidator<CreateEmployeeRequest>
{
    public CreateEmployeeRequestValidator()
    {
        RuleFor(request => request.CompanyId).GreaterThan(0);
        RuleFor(request => request.Email).Cascade(CascadeMode.Stop).NotEmpty().EmailAddress();
        RuleFor(request => request.Password).NotEmpty();
        RuleFor(request => request.PortalId).GreaterThan(0);
        RuleFor(request => request.RoleId).GreaterThan(0);
        RuleFor(request => request.StatusId).GreaterThan(0);
        RuleFor(request => request.Username).NotEmpty();
    }
}
