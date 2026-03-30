using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class ProductsByCategoryConfiguration : IEntityTypeConfiguration<ProductsByCategory>
{
    public void Configure(EntityTypeBuilder<ProductsByCategory> entity) =>
        entity.ToView("Products by Category");
}