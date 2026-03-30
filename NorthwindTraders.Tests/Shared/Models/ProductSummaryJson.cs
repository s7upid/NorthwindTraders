namespace NorthwindTraders.Tests.Shared.Models;

internal sealed record ProductSummaryJson(
    int ProductId,
    string ProductName,
    int? CategoryId,
    decimal? UnitPrice,
    short UnitsInStock);
