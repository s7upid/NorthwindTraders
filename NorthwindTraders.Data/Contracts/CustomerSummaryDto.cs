namespace NorthwindTraders.Data.Contracts;

public sealed record CustomerSummaryDto(
    string CustomerId,
    string CompanyName,
    string? ContactName,
    int OrderCount);
