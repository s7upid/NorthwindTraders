using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class CustomerDemographicConfiguration : IEntityTypeConfiguration<CustomerDemographic>
{
    public void Configure(EntityTypeBuilder<CustomerDemographic> entity)
    {
        entity.HasKey(e => e.CustomerTypeId).IsClustered(false);

        entity.Property(e => e.CustomerTypeId).IsFixedLength();
    }
}
