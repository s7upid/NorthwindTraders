namespace NorthwindTraders.Data.Queries;

public sealed class CustomerQueries(NorthwindContext db, ILogger<CustomerQueries> logger) : ICustomerQueries
{
    /// <inheritdoc />
    public async Task<Result<PagedResultDto<CustomerSummaryDto>>> ListSummariesAsync(PagedListQuery query, CancellationToken cancellationToken)
    {
        try
        {
            string? nameFilter = query.NameFilter;
            int page = query.Page;
            int pageSize = query.PageSize;
            string sortBy = query.SortBy;
            bool sortDescending = query.SortDescending;

            IQueryable<Customer> dbQuery = db.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                string term = nameFilter.Trim();
                dbQuery = dbQuery.Where(c =>
                    c.CompanyName.Contains(term)
                    || (c.ContactName != null && c.ContactName.Contains(term)));
            }

            int totalCount = await dbQuery.CountAsync(cancellationToken);

            dbQuery = ApplyCustomerSort(dbQuery, sortBy, sortDescending);

            int skip = (page - 1) * pageSize;

            List<CustomerSummaryPageRow> pageRows = await dbQuery
                .Skip(skip)
                .Take(pageSize)
                .Select(c => new CustomerSummaryPageRow(
                    c.CustomerId,
                    c.CompanyName,
                    c.ContactName,
                    c.Orders.Count))
                .ToListAsync(cancellationToken);

            if (pageRows.Count == 0)
            {
                return new PagedResultDto<CustomerSummaryDto>([], totalCount, page, pageSize);
            }

            CustomerSummaryDto[] items = [.. pageRows.Select(r => new CustomerSummaryDto(
                r.CustomerId.TrimEnd(),
                r.CompanyName,
                r.ContactName,
                r.OrderCount))];

            return new PagedResultDto<CustomerSummaryDto>(items, totalCount, page, pageSize);
        }
        catch (Exception ex)
        {
            return QueryExceptionMapper.ToFailedResult<PagedResultDto<CustomerSummaryDto>>(
                ex,
                logger,
                "Unable to load customers.",
                "Failed to list customer summaries (filter: {Filter}, page: {Page}, pageSize: {PageSize}).",
                query.NameFilter,
                query.Page,
                query.PageSize);
        }
    }

    /// <inheritdoc />
    public async Task<Result<CustomerDetailDto>> GetDetailAsync(string customerId, CancellationToken cancellationToken)
    {
        try
        {
            string key = ToDatabaseKey(customerId);

            CustomerDetailDto? detail = await db.Customers
                .AsNoTracking()
                .Where(c => c.CustomerId == key)
                .Select(c => new CustomerDetailDto(
                    c.CustomerId.TrimEnd(),
                    c.CompanyName,
                    c.ContactName,
                    c.ContactTitle,
                    c.Address,
                    c.City,
                    c.Region,
                    c.PostalCode,
                    c.Country,
                    c.Phone,
                    c.Fax))
                .FirstOrDefaultAsync(cancellationToken);

            if (detail is null)
            {
                return Result<CustomerDetailDto>.Fail("Customer not found.", ResultCodes.NotFound);
            }

            return detail;
        }
        catch (Exception ex)
        {
            return QueryExceptionMapper.ToFailedResult<CustomerDetailDto>(
                ex,
                logger,
                "Unable to load customer.",
                "Failed to load customer detail for id {CustomerId}.",
                customerId);
        }
    }

    /// <inheritdoc />
    public async Task<Result<PagedResultDto<OrderHistoryItemDto>>> ListCustomerOrdersAsync(
        string customerId,
        PagedListQuery query,
        CancellationToken cancellationToken)
    {
        try
        {
            int page = query.Page;
            int pageSize = query.PageSize;
            string sortBy = query.SortBy;
            bool sortDescending = query.SortDescending;

            string key = ToDatabaseKey(customerId);

            int? orderTotalForCustomer = await db.Customers.AsNoTracking()
                .Where(c => c.CustomerId == key)
                .Select(c => (int?)c.Orders.Count)
                .SingleOrDefaultAsync(cancellationToken);

            if (orderTotalForCustomer is null)
            {
                return Result<PagedResultDto<OrderHistoryItemDto>>.Fail("Customer not found.", ResultCodes.NotFound);
            }

            int totalCount = orderTotalForCustomer.Value;

            if (totalCount == 0)
            {
                return new PagedResultDto<OrderHistoryItemDto>([], 0, page, pageSize);
            }

            IQueryable<Order> baseQuery = db.Orders.AsNoTracking().Where(o => o.CustomerId == key);
            IQueryable<Order> ordered = ApplyOrderSort(baseQuery, sortBy, sortDescending);

            int skip = (page - 1) * pageSize;
            IReadOnlyList<OrderHistoryItemDto> items = await ordered
                .Skip(skip)
                .Take(pageSize)
                .Select(o => new OrderHistoryItemDto(
                    o.OrderId,
                    o.OrderDate,
                    o.OrderDetails.Sum(od => od.UnitPrice * od.Quantity * (1m - (decimal)od.Discount)),
                    o.OrderDetails.Count))
                .ToListAsync(cancellationToken);

            return new PagedResultDto<OrderHistoryItemDto>(items, totalCount, page, pageSize);
        }
        catch (Exception ex)
        {
            return QueryExceptionMapper.ToFailedResult<PagedResultDto<OrderHistoryItemDto>>(
                ex,
                logger,
                "Unable to load orders.",
                "Failed to list orders for customer id {CustomerId}.",
                customerId);
        }
    }

    private static IQueryable<Customer> ApplyCustomerSort(IQueryable<Customer> query, string sortBy, bool desc) =>
        sortBy switch
        {
            CustomerListSort.ContactName => desc
                ? query.OrderByDescending(c => c.ContactName).ThenByDescending(c => c.CustomerId)
                : query.OrderBy(c => c.ContactName).ThenBy(c => c.CustomerId),
            CustomerListSort.CustomerId => desc
                ? query.OrderByDescending(c => c.CustomerId)
                : query.OrderBy(c => c.CustomerId),
            CustomerListSort.OrderCount => desc
                ? query.OrderByDescending(c => c.Orders.Count).ThenBy(c => c.CompanyName)
                : query.OrderBy(c => c.Orders.Count).ThenBy(c => c.CompanyName),
            _ => desc
                ? query.OrderByDescending(c => c.CompanyName).ThenByDescending(c => c.CustomerId)
                : query.OrderBy(c => c.CompanyName).ThenBy(c => c.CustomerId),
        };

    private static IQueryable<Order> ApplyOrderSort(IQueryable<Order> query, string sortBy, bool desc) =>
        sortBy switch
        {
            CustomerOrdersListSort.OrderId => desc
                ? query.OrderByDescending(o => o.OrderId)
                : query.OrderBy(o => o.OrderId),
            CustomerOrdersListSort.TotalValue => desc
                ? query.OrderByDescending(o =>
                    o.OrderDetails.Sum(od => od.UnitPrice * od.Quantity * (1m - (decimal)od.Discount)))
                : query.OrderBy(o =>
                    o.OrderDetails.Sum(od => od.UnitPrice * od.Quantity * (1m - (decimal)od.Discount))),
            CustomerOrdersListSort.ProductLineCount => desc
                ? query.OrderByDescending(o => o.OrderDetails.Count)
                : query.OrderBy(o => o.OrderDetails.Count),
            _ => desc
                ? query.OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderId)
                : query.OrderBy(o => o.OrderDate).ThenBy(o => o.OrderId),
        };

    private sealed record CustomerSummaryPageRow(
        string CustomerId,
        string CompanyName,
        string? ContactName,
        int OrderCount);

    private static string ToDatabaseKey(string customerId)
    {
        string t = customerId.Trim();
        if (t.Length > 5)
        {
            return t;
        }

        return t.PadRight(5, ' ');
    }
}
