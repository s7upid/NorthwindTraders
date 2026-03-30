namespace NorthwindTraders.Api.Controllers;

/// <summary>
/// Exposes customer directory APIs: paged listing, order history per customer, and customer profile by ID.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController(
    ICustomerQueries customerQueries,
    ILogger<CustomersController> logger) : ControllerBase
{
    /// <summary>
    /// Retrieves a paged list of customers with optional company or contact name filter and server-side sorting.
    /// </summary>
    /// <param name="request">Paging, name filter, and sort options.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>
    /// Paged customer summaries with total count on success; validation or service errors map to the appropriate status codes.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> GetCustomers(
        [FromQuery][CustomizeValidator(RuleSet = "customerList")] PagedListRequest request,
        CancellationToken cancellationToken)
    {
        PagedListQuery pagedListQuery = PagedListRequestMapper.ToCustomerSummariesQuery(request);

        Result<PagedResultDto<CustomerSummaryDto>> result = await customerQueries.ListSummariesAsync(pagedListQuery, cancellationToken);
        return result.ToActionResult(this, logger);
    }

    /// <summary>
    /// Retrieves a paged order history for the specified customer, including totals and line counts per order.
    /// </summary>
    /// <param name="customerId">Route-bound Northwind customer identifier (for example ALFKI).</param>
    /// <param name="request">Paging and sort options (do not send name).</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>
    /// Paged order history on success; 404 if the customer does not exist; other failures map to validation or service status codes.
    /// </returns>
    [HttpGet("{customerId}/orders")]
    public async Task<IActionResult> GetCustomerOrders(
        [FromRoute] string customerId,
        [FromQuery][CustomizeValidator(RuleSet = "customerOrders")] PagedListRequest request,
        CancellationToken cancellationToken)
    {
        PagedListQuery pagedListQuery = PagedListRequestMapper.ToCustomerOrdersQuery(request);

        Result<PagedResultDto<OrderHistoryItemDto>> result = await customerQueries.ListCustomerOrdersAsync(customerId.Trim(), pagedListQuery, cancellationToken);
        return result.ToActionResult(this, logger);
    }

    /// <summary>
    /// Retrieves full profile details for a customer by its Northwind identifier.
    /// </summary>
    /// <param name="customerId">Route-bound Northwind customer identifier (for example ALFKI).</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>
    /// Customer detail including address and contact fields on success; 404 if the customer does not exist; other failures map to validation or service status codes.
    /// </returns>
    [HttpGet("{customerId}")]
    public async Task<IActionResult> GetCustomer(
        [FromRoute] string customerId,
        CancellationToken cancellationToken)
    {
        Result<CustomerDetailDto> result = await customerQueries.GetDetailAsync(customerId.Trim(), cancellationToken);
        return result.ToActionResult(this, logger);
    }
}
