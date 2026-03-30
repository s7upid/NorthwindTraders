using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class OrderDetailsExtendedConfiguration : IEntityTypeConfiguration<OrderDetailsExtended>
{
    public void Configure(EntityTypeBuilder<OrderDetailsExtended> entity) =>
        entity.ToView("Order Details Extended");
}
