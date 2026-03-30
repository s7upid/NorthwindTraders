namespace NorthwindTraders.Data.Dtos;

public static class ProductListSort
{
    public const string ProductName = "productname";
    public const string ProductId = "productid";
    public const string CategoryId = "categoryid";
    public const string UnitPrice = "unitprice";
    public const string UnitsInStock = "unitsinstock";

    public const string Default = ProductName;

    private static readonly HashSet<string> Allowed =
    [
        ProductName, ProductId, CategoryId, UnitPrice, UnitsInStock,
    ];

    public static bool IsAllowed(string? sortBy) =>
        string.IsNullOrWhiteSpace(sortBy) || Allowed.Contains(sortBy.Trim().ToLowerInvariant());

    /// <summary>
    /// Applies list sort for active product queries (SortBy is normalized lowercase).
    /// </summary>
    public static IQueryable<Product> ApplySort(IQueryable<Product> query, string sortBy, bool desc) =>
        sortBy switch
        {
            ProductId => desc
                ? query.OrderByDescending(p => p.ProductId)
                : query.OrderBy(p => p.ProductId),
            CategoryId => desc
                ? query.OrderByDescending(p => p.CategoryId).ThenBy(p => p.ProductName)
                : query.OrderBy(p => p.CategoryId).ThenBy(p => p.ProductName),
            UnitPrice => desc
                ? query.OrderByDescending(p => p.UnitPrice).ThenBy(p => p.ProductName)
                : query.OrderBy(p => p.UnitPrice).ThenBy(p => p.ProductName),
            UnitsInStock => desc
                ? query.OrderByDescending(p => p.UnitsInStock).ThenBy(p => p.ProductName)
                : query.OrderBy(p => p.UnitsInStock).ThenBy(p => p.ProductName),
            _ => desc
                ? query.OrderByDescending(p => p.ProductName).ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.ProductName).ThenBy(p => p.ProductId),
        };
}
