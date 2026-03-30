namespace NorthwindTraders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(
    IProductQueries products,
    ILogger<ProductsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync(
        [FromQuery] PagedResultQuery query,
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
