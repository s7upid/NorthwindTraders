using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> entity)
    {
        entity.HasOne(d => d.ReportsToNavigation).WithMany(p => p.InverseReportsToNavigation).HasConstraintName("FK_Employees_Employees");

        entity.HasMany(d => d.Territories).WithMany(p => p.Employees)
            .UsingEntity<Dictionary<string, object>>(
                "EmployeeTerritory",
                r => r.HasOne<Territory>().WithMany()
                    .HasForeignKey("TerritoryId")
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmployeeTerritories_Territories"),
                l => l.HasOne<Employee>().WithMany()
                    .HasForeignKey("EmployeeId")
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmployeeTerritories_Employees"),
                j =>
                {
                    j.HasKey("EmployeeId", "TerritoryId").IsClustered(false);
                    j.ToTable("EmployeeTerritories");
                    j.IndexerProperty<int>("EmployeeId").HasColumnName("EmployeeID");
                    j.IndexerProperty<string>("TerritoryId")
                        .HasMaxLength(20)
                        .HasColumnName("TerritoryID");
                });
    }
}
