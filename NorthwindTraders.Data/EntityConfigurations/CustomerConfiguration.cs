using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> entity)
    {
        entity.Property(e => e.CustomerId).IsFixedLength();

        entity.HasMany(d => d.CustomerTypes).WithMany(p => p.Customers)
            .UsingEntity<Dictionary<string, object>>(
                "CustomerCustomerDemo",
                r => r.HasOne<CustomerDemographic>().WithMany()
                    .HasForeignKey("CustomerTypeId")
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CustomerCustomerDemo"),
                l => l.HasOne<Customer>().WithMany()
                    .HasForeignKey("CustomerId")
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CustomerCustomerDemo_Customers"),
                j =>
                {
                    j.HasKey("CustomerId", "CustomerTypeId").IsClustered(false);
                    j.ToTable("CustomerCustomerDemo");
                    j.IndexerProperty<string>("CustomerId")
                        .HasMaxLength(5)
                        .IsFixedLength()
                        .HasColumnName("CustomerID");
                    j.IndexerProperty<string>("CustomerTypeId")
                        .HasMaxLength(10)
                        .IsFixedLength()
                        .HasColumnName("CustomerTypeID");
                });
    }
}
