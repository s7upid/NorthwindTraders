using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class ProductsAboveAveragePriceConfiguration : IEntityTypeConfiguration<ProductsAboveAveragePrice>
{
    public void Configure(EntityTypeBuilder<ProductsAboveAveragePrice> entity) =>
        entity.ToView("Products Above Average Price");
}
