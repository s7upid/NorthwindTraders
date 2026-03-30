using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class AlphabeticalListOfProductConfiguration : IEntityTypeConfiguration<AlphabeticalListOfProduct>
{
    public void Configure(EntityTypeBuilder<AlphabeticalListOfProduct> entity) =>
        entity.ToView("Alphabetical list of products");
}
