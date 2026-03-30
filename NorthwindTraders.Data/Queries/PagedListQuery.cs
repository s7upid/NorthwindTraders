namespace NorthwindTraders.Data.Queries;

/// <summary>
/// Normalized paging, optional name filter, and sort options for catalog-style list queries.
/// SortBy is lowercase (see <see cref="CustomerListSort"/> and related static sort-key classes).
/// </summary>
public sealed record PagedListQuery(
    string? NameFilter,
    int Page,
    int PageSize,
    string SortBy,
    bool SortDescending);
