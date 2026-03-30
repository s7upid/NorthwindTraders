using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> entity)
    {
        entity.HasKey(e => e.RegionId).IsClustered(false);

        entity.Property(e => e.RegionId).ValueGeneratedNever();
        entity.Property(e => e.RegionDescription).IsFixedLength();
    }
}
