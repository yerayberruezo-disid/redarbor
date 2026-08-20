namespace Redarbor.Application.Employees.Validators;

public class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeRequest>
{
    public UpdateEmployeeRequestValidator()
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
