namespace NorthwindTraders.Data.Queries;

public interface ICustomerQueries
{
    /// <summary>
    /// Returns a paged list of customer summaries with optional name filter and sorting.
    /// </summary>
    Task<Result<PagedResultDto<CustomerSummaryDto>>> ListSummariesAsync(PagedListQuery query, CancellationToken cancellationToken);

    /// <summary>
    /// Returns full customer profile details for the given Northwind customer id, or not found.
    /// </summary>
    Task<Result<CustomerDetailDto>> GetDetailAsync(string customerId, CancellationToken cancellationToken);

    /// <summary>
    /// Returns a paged order history for the customer, or not found when the customer id does not exist.
    /// </summary>
    Task<Result<PagedResultDto<OrderHistoryItemDto>>> ListCustomerOrdersAsync(string customerId, PagedListQuery query, CancellationToken cancellationToken);
}
