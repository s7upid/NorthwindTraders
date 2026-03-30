namespace NorthwindTraders.Api.Models.Requests;

internal static class PagedListRequestMapper
{
    public static PagedListQuery ToCustomerSummariesQuery(PagedListRequest request)
    {
        string sortBy = string.IsNullOrWhiteSpace(request.SortBy)
            ? CustomerListSort.Default
            : request.SortBy.Trim().ToLowerInvariant();

        return new PagedListQuery(
            string.IsNullOrWhiteSpace(request.Name) ? null : request.Name.Trim(),
            request.Page,
            request.PageSize,
            sortBy,
            string.Equals(request.SortDir, "desc", StringComparison.OrdinalIgnoreCase));
    }

    public static PagedListQuery ToCustomerOrdersQuery(PagedListRequest request)
    {
        string sortBy = string.IsNullOrWhiteSpace(request.SortBy)
            ? CustomerOrdersListSort.Default
            : request.SortBy.Trim().ToLowerInvariant();

        bool sortDescending = string.IsNullOrWhiteSpace(request.SortDir)
            ? sortBy == CustomerOrdersListSort.OrderDate
            : string.Equals(request.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

        return new PagedListQuery(null, request.Page, request.PageSize, sortBy, sortDescending);
    }

    public static PagedListQuery ToActiveProductsQuery(PagedListRequest request)
    {
        string sortBy = string.IsNullOrWhiteSpace(request.SortBy)
            ? ProductListSort.Default
            : request.SortBy.Trim().ToLowerInvariant();

        return new PagedListQuery(
            string.IsNullOrWhiteSpace(request.Name) ? null : request.Name.Trim(),
            request.Page,
            request.PageSize,
            sortBy,
            string.Equals(request.SortDir, "desc", StringComparison.OrdinalIgnoreCase));
    }
}
