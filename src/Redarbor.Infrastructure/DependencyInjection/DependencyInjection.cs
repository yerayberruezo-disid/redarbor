namespace Redarbor.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    private const string ConnectionStringName = "RedarborDatabase";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' was not found.");

        services.AddDbContext<RedarborDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IEmployeeReadRepository, EmployeeReadRepository>();
        services.AddScoped<IEmployeeWriteRepository>(_ => new EmployeeWriteRepository(connectionString));

        return services;
    }
}
