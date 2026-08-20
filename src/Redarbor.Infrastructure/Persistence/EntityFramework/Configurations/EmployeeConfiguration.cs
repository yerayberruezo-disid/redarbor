namespace Redarbor.Infrastructure.Persistence.EntityFramework.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employee");

        builder.HasKey(employee => employee.Id);

        builder.Property(employee => employee.Id)
            .ValueGeneratedOnAdd();

        builder.Property(employee => employee.CompanyId)
            .IsRequired();

        builder.Property(employee => employee.CreatedOn)
            .HasColumnType("datetime2");

        builder.Property(employee => employee.DeletedOn)
            .HasColumnType("datetime2");

        builder.Property(employee => employee.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(employee => employee.Fax)
            .HasMaxLength(50);

        builder.Property(employee => employee.Name)
            .HasMaxLength(200);

        builder.Property(employee => employee.Lastlogin)
            .HasColumnType("datetime2");

        builder.Property(employee => employee.Password)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(employee => employee.PortalId)
            .IsRequired();

        builder.Property(employee => employee.RoleId)
            .IsRequired();

        builder.Property(employee => employee.StatusId)
            .IsRequired();

        builder.Property(employee => employee.Telephone)
            .HasMaxLength(50);

        builder.Property(employee => employee.UpdatedOn)
            .HasColumnType("datetime2");

        builder.Property(employee => employee.Username)
            .IsRequired()
            .HasMaxLength(100);
    }
}
