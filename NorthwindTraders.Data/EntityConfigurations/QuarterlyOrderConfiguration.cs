using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class QuarterlyOrderConfiguration : IEntityTypeConfiguration<QuarterlyOrder>
{
    public void Configure(EntityTypeBuilder<QuarterlyOrder> entity)
    {
        entity.ToView("Quarterly Orders");

        entity.Property(e => e.CustomerId).IsFixedLength();
    }
}
