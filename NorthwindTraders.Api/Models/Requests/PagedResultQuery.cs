namespace NorthwindTraders.Api.Models.Requests;

public sealed class PagedResultQuery
{
    public string? Name { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 100;

    public string? SortBy { get; set; }

    public string? SortDir { get; set; }
}
