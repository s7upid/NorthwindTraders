namespace NorthwindTraders.Api.Controllers;

/// <summary>
/// Exposes product catalog APIs for listing active (non-discontinued) products.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(
    IProductQueries products,
    ILogger<ProductsController> logger) : ControllerBase
{
    /// <summary>
    /// Retrieves a paged list of active products with optional name filter and server-side sorting.
    /// </summary>
    /// <param name="query">Paging, name filter, and sort options.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>
    /// Paged product summaries with total count on success; validation or service errors map to the appropriate status codes.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> GetAsync(
        [FromQuery][CustomizeValidator(RuleSet = "productList")] PagedResultQuery query,
        CancellationToken cancellationToken)
    {
        string sortBy = string.IsNullOrWhiteSpace(query.SortBy)
            ? ProductListSort.Default
            : query.SortBy.Trim().ToLowerInvariant();

        PagedListQuery listQuery = new(
            string.IsNullOrWhiteSpace(query.Name) ? null : query.Name.Trim(),
            query.Page,
            query.PageSize,
            sortBy,
            string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase));

        Result<PagedResultDto<ProductSummaryDto>> result = await products.ListActiveAsync(listQuery, cancellationToken);
        return result.ToActionResult(this, logger);
    }
}
