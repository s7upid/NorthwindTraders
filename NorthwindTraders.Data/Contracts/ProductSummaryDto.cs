namespace NorthwindTraders.Data.Contracts;

public sealed record ProductSummaryDto(
    int ProductId,
    string ProductName,
    int? CategoryId,
    decimal? UnitPrice,
    short UnitsInStock);
