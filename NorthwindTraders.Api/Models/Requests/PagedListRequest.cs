namespace NorthwindTraders.Api.Models.Requests;

/// <summary>
/// Query-string binding for paged list endpoints; controllers map this to <c>PagedListQuery</c> after normalization.
/// </summary>
public sealed class PagedListRequest
{
    public string? Name { get; set; }

    public int Page { get; set; } = ValidationLimits.DefaultPage;

    public int PageSize { get; set; } = ValidationLimits.DefaultPageSize;

    public string? SortBy { get; set; }

    public string? SortDir { get; set; }
}
