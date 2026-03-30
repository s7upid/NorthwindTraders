using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class CategorySalesFor1997Configuration : IEntityTypeConfiguration<CategorySalesFor1997>
{
    public void Configure(EntityTypeBuilder<CategorySalesFor1997> entity) =>
        entity.ToView("Category Sales for 1997");
}
