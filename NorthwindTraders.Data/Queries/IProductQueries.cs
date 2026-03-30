namespace NorthwindTraders.Data.Queries;

public interface IProductQueries
{
    /// <summary>
    /// Returns a paged list of active (non-discontinued) products with optional name filter and sorting.
    /// </summary>
    Task<Result<PagedResultDto<ProductSummaryDto>>> ListActiveAsync(PagedListQuery query, CancellationToken cancellationToken);
}
