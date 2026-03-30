namespace NorthwindTraders.Tests.Shared;

/// <summary>Integration test URLs under <c>/api</c> (single place to change route prefixes).</summary>
internal static class ApiRoutes
{
    public const string Customers = "/api/customers";
    public const string Products = "/api/products";

    public static string CustomersList(string? query = null) =>
        string.IsNullOrEmpty(query) ? Customers : $"{Customers}?{query}";

    public static string Customer(string customerId) =>
        $"{Customers}/{Uri.EscapeDataString(customerId)}";

    public static string CustomerOrders(string customerId) =>
        $"{Customers}/{Uri.EscapeDataString(customerId)}/orders";

    public static string ProductsList(string? query = null) =>
        string.IsNullOrEmpty(query) ? Products : $"{Products}?{query}";
}
