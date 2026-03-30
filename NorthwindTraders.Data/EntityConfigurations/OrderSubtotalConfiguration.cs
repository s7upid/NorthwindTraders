using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class OrderSubtotalConfiguration : IEntityTypeConfiguration<OrderSubtotal>
{
    public void Configure(EntityTypeBuilder<OrderSubtotal> entity) =>
        entity.ToView("Order Subtotals");
}
