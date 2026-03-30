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

            dbQuery = ProductListSort.ApplySort(dbQuery, sortBy, sortDescending);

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

            return Result<PagedResultDto<ProductSummaryDto>>.Ok(
                new PagedResultDto<ProductSummaryDto>(items, totalCount, page, pageSize));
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
}
