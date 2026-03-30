namespace NorthwindTraders.Api.Models.Requests;

public sealed class PagedResultQuery
{
    public string? Name { get; set; }

    public int Page { get; set; } = ValidationLimits.DefaultPage;

    public int PageSize { get; set; } = ValidationLimits.DefaultPageSize;

    public string? SortBy { get; set; }

    public string? SortDir { get; set; }
}
