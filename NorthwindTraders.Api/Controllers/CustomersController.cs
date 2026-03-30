namespace NorthwindTraders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController(
    ICustomerQueries customers,
    ILogger<CustomersController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCustomers(
        [FromQuery] PagedResultQuery query,
        CancellationToken cancellationToken)
    {
        string sortBy = string.IsNullOrWhiteSpace(query.SortBy) ? CustomerListSort.Default : query.SortBy.Trim().ToLowerInvariant();

        PagedListQuery listQuery = new(
            string.IsNullOrWhiteSpace(query.Name) ? null : query.Name.Trim(),
            query.Page,
            query.PageSize,
            sortBy,
            string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase));

        Result<PagedResultDto<CustomerSummaryDto>> result = await customers.ListSummariesAsync(listQuery, cancellationToken);
        return result.ToActionResult(this, logger);
    }

    [HttpGet("{customerId}/orders")]
    public async Task<IActionResult> GetCustomerOrders(
        [FromRoute] string customerId,
        [FromQuery] PagedResultQuery query,
        CancellationToken cancellationToken)
    {
        string sortBy = string.IsNullOrWhiteSpace(query.SortBy)
            ? CustomerOrdersListSort.Default
            : query.SortBy.Trim().ToLowerInvariant();
        bool sortDescending = string.IsNullOrWhiteSpace(query.SortDir)
            ? sortBy == CustomerOrdersListSort.OrderDate
            : string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

        PagedListQuery listQuery = new(null, query.Page, query.PageSize, sortBy, sortDescending);

        Result<PagedResultDto<OrderHistoryItemDto>> result = await customers.ListCustomerOrdersAsync(customerId.Trim(), listQuery, cancellationToken);
        return result.ToActionResult(this, logger);
    }

    [HttpGet("{customerId}")]
    public async Task<IActionResult> GetCustomer(
        [FromRoute] string customerId,
        CancellationToken cancellationToken)
    {
        Result<CustomerDetailDto> result = await customers.GetDetailAsync(customerId.Trim(), cancellationToken);
        return result.ToActionResult(this, logger);
    }
}
