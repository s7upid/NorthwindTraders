namespace NorthwindTraders.Data.Dtos;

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
