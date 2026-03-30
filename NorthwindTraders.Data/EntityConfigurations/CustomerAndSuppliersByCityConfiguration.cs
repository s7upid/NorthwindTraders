using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class CustomerAndSuppliersByCityConfiguration : IEntityTypeConfiguration<CustomerAndSuppliersByCity>
{
    public void Configure(EntityTypeBuilder<CustomerAndSuppliersByCity> entity) =>
        entity.ToView("Customer and Suppliers by City");
}
