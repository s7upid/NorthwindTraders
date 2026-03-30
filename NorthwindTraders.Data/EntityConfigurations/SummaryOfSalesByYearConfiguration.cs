using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class SummaryOfSalesByYearConfiguration : IEntityTypeConfiguration<SummaryOfSalesByYear>
{
    public void Configure(EntityTypeBuilder<SummaryOfSalesByYear> entity) =>
        entity.ToView("Summary of Sales by Year");
}
