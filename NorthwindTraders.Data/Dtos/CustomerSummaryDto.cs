namespace NorthwindTraders.Data.Dtos;

public sealed record CustomerSummaryDto(
    string CustomerId,
    string CompanyName,
    string? ContactName,
    int OrderCount);
