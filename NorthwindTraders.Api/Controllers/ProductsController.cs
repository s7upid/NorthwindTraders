namespace NorthwindTraders.Api.Controllers;

/// <summary>
/// Exposes product catalog APIs for listing active (non-discontinued) products.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(
    IProductQueries productQueries,
    ILogger<ProductsController> logger) : ControllerBase
{
    /// <summary>
    /// Retrieves a paged list of active products with optional name filter and server-side sorting.
    /// </summary>
    /// <param name="request">Paging, name filter, and sort options.</param>
    /// <param name="cancellationToken">Cancellation token for the operation.</param>
    /// <returns>
    /// Paged product summaries with total count on success; validation or service errors map to the appropriate status codes.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromQuery][CustomizeValidator(RuleSet = "productList")] PagedListRequest request,
        CancellationToken cancellationToken)
    {
        PagedListQuery pagedListQuery = PagedListRequestMapper.ToActiveProductsQuery(request);

        Result<PagedResultDto<ProductSummaryDto>> result = await productQueries.ListActiveAsync(pagedListQuery, cancellationToken);

        return result.ToActionResult(this, logger);
    }
}
