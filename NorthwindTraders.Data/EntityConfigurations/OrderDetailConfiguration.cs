using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NorthwindTraders.Data.EntityConfigurations;

internal sealed class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>
{
    public void Configure(EntityTypeBuilder<OrderDetail> entity)
    {
        entity.HasKey(e => new { e.OrderId, e.ProductId }).HasName("PK_Order_Details");

        entity.Property(e => e.Quantity).HasDefaultValue((short)1, "DF_Order_Details_Quantity");

        entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Order_Details_Orders");

        entity.HasOne(d => d.Product).WithMany(p => p.OrderDetails)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Order_Details_Products");
    }
}
