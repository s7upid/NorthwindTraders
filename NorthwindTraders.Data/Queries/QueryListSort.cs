namespace NorthwindTraders.Data.Queries;

public static class CustomerListSort
{
    public const string CompanyName = "companyname";
    public const string ContactName = "contactname";
    public const string CustomerId = "customerid";
    public const string OrderCount = "ordercount";

    public const string Default = CompanyName;

    private static readonly HashSet<string> Allowed =
    [
        CompanyName, ContactName, CustomerId, OrderCount,
    ];

    public static bool IsAllowed(string? sortBy) =>
        string.IsNullOrWhiteSpace(sortBy) || Allowed.Contains(sortBy.Trim().ToLowerInvariant());
}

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
}

public static class CustomerOrdersListSort
{
    public const string OrderDate = "orderdate";
    public const string OrderId = "orderid";
    public const string TotalValue = "totalvalue";
    public const string ProductLineCount = "productlinecount";

    public const string Default = OrderDate;

    private static readonly HashSet<string> Allowed =
    [
        OrderDate, OrderId, TotalValue, ProductLineCount,
    ];

    public static bool IsAllowed(string? sortBy) =>
        string.IsNullOrWhiteSpace(sortBy) || Allowed.Contains(sortBy.Trim().ToLowerInvariant());
}
