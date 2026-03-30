using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class CurrentProductListConfiguration : IEntityTypeConfiguration<CurrentProductList>
{
    public void Configure(EntityTypeBuilder<CurrentProductList> entity)
    {
        entity.ToView("Current Product List");

        entity.Property(e => e.ProductId).ValueGeneratedOnAdd();
    }
}
