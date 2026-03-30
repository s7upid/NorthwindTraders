namespace NorthwindTraders.Data.Models.Northwind;


[Keyless]
public partial class OrderSubtotal
{
    [Column("OrderID")]
    public int OrderId { get; set; }
    [Column(TypeName = "money")]
    public decimal? Subtotal { get; set; }
}
