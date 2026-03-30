namespace NorthwindTraders.Data.Models.Northwind;


[Keyless]
public partial class CurrentProductList
{
    [Column("ProductID")]
    public int ProductId { get; set; }
    [StringLength(40)]
    public string ProductName { get; set; } = null!;
}
