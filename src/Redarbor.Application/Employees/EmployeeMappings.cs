namespace Redarbor.Application.Employees;

internal static class EmployeeMappings
{
    public static EmployeeResponse ToResponse(Employee employee) =>
        new()
        {
            Id = employee.Id,
            CompanyId = employee.CompanyId,
            CreatedOn = employee.CreatedOn,
            DeletedOn = employee.DeletedOn,
            Email = employee.Email,
            Fax = employee.Fax,
            Name = employee.Name,
            Lastlogin = employee.Lastlogin,
            Password = employee.Password,
            PortalId = employee.PortalId,
            RoleId = employee.RoleId,
            StatusId = employee.StatusId,
            Telephone = employee.Telephone,
            UpdatedOn = employee.UpdatedOn,
            Username = employee.Username
        };

    public static Employee ToDomain(CreateEmployeeRequest request) =>
        new()
        {
            CompanyId = request.CompanyId,
            CreatedOn = request.CreatedOn,
            DeletedOn = request.DeletedOn,
            Email = request.Email,
            Fax = request.Fax,
            Name = request.Name,
            Lastlogin = request.Lastlogin,
            Password = request.Password,
            PortalId = request.PortalId,
            RoleId = request.RoleId,
            StatusId = request.StatusId,
            Telephone = request.Telephone,
            UpdatedOn = request.UpdatedOn,
            Username = request.Username
        };

    public static Employee ToDomain(UpdateEmployeeRequest request) =>
        new()
        {
            CompanyId = request.CompanyId,
            CreatedOn = request.CreatedOn,
            DeletedOn = request.DeletedOn,
            Email = request.Email,
            Fax = request.Fax,
            Name = request.Name,
            Lastlogin = request.Lastlogin,
            Password = request.Password,
            PortalId = request.PortalId,
            RoleId = request.RoleId,
            StatusId = request.StatusId,
            Telephone = request.Telephone,
            UpdatedOn = request.UpdatedOn,
            Username = request.Username
        };
}
