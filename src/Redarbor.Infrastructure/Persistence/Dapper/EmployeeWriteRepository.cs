namespace Redarbor.Infrastructure.Persistence.Dapper;

public class EmployeeWriteRepository : IEmployeeWriteRepository
{
    private readonly string _connectionString;

    public EmployeeWriteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<int> CreateEmployeeAsync(Employee employee, CancellationToken cancellationToken)
    {
        const string sql = @"
            INSERT INTO Employee (
                CompanyId,
                CreatedOn,
                DeletedOn,
                Email,
                Fax,
                Name,
                Lastlogin,
                Password,
                PortalId,
                RoleId,
                StatusId,
                Telephone,
                UpdatedOn,
                Username)
            VALUES (
                @CompanyId,
                @CreatedOn,
                @DeletedOn,
                @Email,
                @Fax,
                @Name,
                @Lastlogin,
                @Password,
                @PortalId,
                @RoleId,
                @StatusId,
                @Telephone,
                @UpdatedOn,
                @Username);
            SELECT CAST(SCOPE_IDENTITY() AS int);";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, employee, cancellationToken: cancellationToken));
    }

    public async Task<bool> UpdateEmployeeAsync(int id, Employee employee, CancellationToken cancellationToken)
    {
        const string sql = @"
            UPDATE Employee
            SET CompanyId = @CompanyId,
                CreatedOn = @CreatedOn,
                DeletedOn = @DeletedOn,
                Email = @Email,
                Fax = @Fax,
                Name = @Name,
                Lastlogin = @Lastlogin,
                Password = @Password,
                PortalId = @PortalId,
                RoleId = @RoleId,
                StatusId = @StatusId,
                Telephone = @Telephone,
                UpdatedOn = @UpdatedOn,
                Username = @Username
            WHERE Id = @Id;";

        var parameters = new
        {
            Id = id,
            employee.CompanyId,
            employee.CreatedOn,
            employee.DeletedOn,
            employee.Email,
            employee.Fax,
            employee.Name,
            employee.Lastlogin,
            employee.Password,
            employee.PortalId,
            employee.RoleId,
            employee.StatusId,
            employee.Telephone,
            employee.UpdatedOn,
            employee.Username
        };

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var affectedRows = await connection.ExecuteAsync(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));

        return affectedRows > 0;
    }

    public async Task<bool> DeleteEmployeeAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = @"
            DELETE FROM Employee
            WHERE Id = @Id;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var affectedRows = await connection.ExecuteAsync(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));

        return affectedRows > 0;
    }
}
