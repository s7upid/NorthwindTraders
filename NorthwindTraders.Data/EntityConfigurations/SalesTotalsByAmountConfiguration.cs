using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class SalesTotalsByAmountConfiguration : IEntityTypeConfiguration<SalesTotalsByAmount>
{
    public void Configure(EntityTypeBuilder<SalesTotalsByAmount> entity) =>
        entity.ToView("Sales Totals by Amount");
}
