namespace NorthwindTraders.Tests.Shared.Models;

internal sealed record CustomerSummaryJson(string CustomerId, string CompanyName, string? ContactName, int OrderCount);
