namespace NorthwindTraders.Tests.Shared.Models;

internal sealed record CustomerDetailJson(
    string CustomerId,
    string CompanyName,
    string? ContactName);
