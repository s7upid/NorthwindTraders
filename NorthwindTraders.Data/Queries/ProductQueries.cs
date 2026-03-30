namespace NorthwindTraders.Data.Queries;

public sealed class ProductQueries(NorthwindContext db, ILogger<ProductQueries> logger) : IProductQueries
{
    /// <inheritdoc />
    public async Task<Result<PagedResultDto<ProductSummaryDto>>> ListActiveAsync(PagedListQuery query, CancellationToken cancellationToken)
    {
        try
        {
            string? nameFilter = query.NameFilter;
            int page = query.Page;
            int pageSize = query.PageSize;
            string sortBy = query.SortBy;
            bool sortDescending = query.SortDescending;

            IQueryable<Product> dbQuery = db.Products.AsNoTracking().Where(p => !p.Discontinued);

            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                string term = nameFilter.Trim();
                dbQuery = dbQuery.Where(p => p.ProductName.Contains(term));
            }

            int totalCount = await dbQuery.CountAsync(cancellationToken);

            dbQuery = ApplyProductSort(dbQuery, sortBy, sortDescending);

            int skip = (page - 1) * pageSize;
            IReadOnlyList<ProductSummaryDto> items = await dbQuery
                .Skip(skip)
                .Take(pageSize)
                .Select(p => new ProductSummaryDto(
                    p.ProductId,
                    p.ProductName,
                    p.CategoryId,
                    p.UnitPrice,
                    p.UnitsInStock ?? 0))
                .ToListAsync(cancellationToken);

            return Result<PagedResultDto<ProductSummaryDto>>.Ok(new PagedResultDto<ProductSummaryDto>(items, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Failed to list products (page: {Page}, pageSize: {PageSize}).",
                query.Page,
                query.PageSize);

            return Result<PagedResultDto<ProductSummaryDto>>.Fail(
                "Unable to load products.",
                ResultCodes.InternalError);
        }
    }

    private static IQueryable<Product> ApplyProductSort(IQueryable<Product> query, string sortBy, bool desc) =>
        sortBy switch
        {
            ProductListSort.ProductId => desc
                ? query.OrderByDescending(p => p.ProductId)
                : query.OrderBy(p => p.ProductId),
            ProductListSort.CategoryId => desc
                ? query.OrderByDescending(p => p.CategoryId).ThenBy(p => p.ProductName)
                : query.OrderBy(p => p.CategoryId).ThenBy(p => p.ProductName),
            ProductListSort.UnitPrice => desc
                ? query.OrderByDescending(p => p.UnitPrice).ThenBy(p => p.ProductName)
                : query.OrderBy(p => p.UnitPrice).ThenBy(p => p.ProductName),
            ProductListSort.UnitsInStock => desc
                ? query.OrderByDescending(p => p.UnitsInStock).ThenBy(p => p.ProductName)
                : query.OrderBy(p => p.UnitsInStock).ThenBy(p => p.ProductName),
            _ => desc
                ? query.OrderByDescending(p => p.ProductName).ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.ProductName).ThenBy(p => p.ProductId),
        };
}
