using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class SalesByCategoryConfiguration : IEntityTypeConfiguration<SalesByCategory>
{
    public void Configure(EntityTypeBuilder<SalesByCategory> entity) =>
        entity.ToView("Sales by Category");
}
