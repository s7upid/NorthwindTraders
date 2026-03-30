namespace NorthwindTraders.Data.Dtos;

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
