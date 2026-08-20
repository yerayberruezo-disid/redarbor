namespace Redarbor.Infrastructure.Persistence.EntityFramework;

public class RedarborDbContext : DbContext
{
    public RedarborDbContext(DbContextOptions<RedarborDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RedarborDbContext).Assembly);
    }
}
