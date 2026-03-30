using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class OrdersQryConfiguration : IEntityTypeConfiguration<OrdersQry>
{
    public void Configure(EntityTypeBuilder<OrdersQry> entity)
    {
        entity.ToView("Orders Qry");

        entity.Property(e => e.CustomerId).IsFixedLength();
    }
}
