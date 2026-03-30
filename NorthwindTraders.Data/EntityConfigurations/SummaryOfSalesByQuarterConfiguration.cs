using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class SummaryOfSalesByQuarterConfiguration : IEntityTypeConfiguration<SummaryOfSalesByQuarter>
{
    public void Configure(EntityTypeBuilder<SummaryOfSalesByQuarter> entity) =>
        entity.ToView("Summary of Sales by Quarter");
}
