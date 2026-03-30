namespace NorthwindTraders.Data.Models.Northwind;


[Keyless]
public partial class ProductsAboveAveragePrice
{
    [StringLength(40)]
    public string ProductName { get; set; } = null!;
    [Column(TypeName = "money")]
    public decimal? UnitPrice { get; set; }
}
