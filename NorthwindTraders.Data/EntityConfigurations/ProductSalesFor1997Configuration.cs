using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class ProductSalesFor1997Configuration : IEntityTypeConfiguration<ProductSalesFor1997>
{
    public void Configure(EntityTypeBuilder<ProductSalesFor1997> entity) =>
        entity.ToView("Product Sales for 1997");
}
