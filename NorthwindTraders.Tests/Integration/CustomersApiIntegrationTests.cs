namespace NorthwindTraders.Tests.Integration;

public sealed class CustomersApiIntegrationTests(TestingWebApplicationFactory factory)
    : IClassFixture<TestingWebApplicationFactory>, IAsyncLifetime
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Single seeded customer; change here only — tests and <see cref="InitializeAsync"/> use these values.</summary>
    private const string SeedCustomerId = "ALFKI";
    private const string SeedCompanyName = "Alfreds Futterkiste";
    private const string SeedContactName = "Maria Anders";
    private const string SeedCity = "Berlin";

    /// <summary>Substring passed to <c>?name=</c> for contact filter test.</summary>
    private const string SeedContactNameSearchTerm = "Maria";

    private static readonly DateTimeOffset SeedOrderDate = new(2024, 6, 15, 12, 0, 0, TimeSpan.Zero);

    private const decimal SeedOrderLineUnitPrice = 34.80m;
    private const short SeedOrderLineQuantity = 2;
    private const float SeedOrderLineDiscount = 0.05f;

    private static decimal ExpectedSeedOrderTotalValue =>
        SeedOrderLineUnitPrice * SeedOrderLineQuantity * (1m - (decimal)SeedOrderLineDiscount);

    private readonly HttpClient _client = factory.CreateClient();
    private readonly TestingWebApplicationFactory _factory = factory;

    public async Task InitializeAsync()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        NorthwindContext db = scope.ServiceProvider.GetRequiredService<NorthwindContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();

        Customer customer = new()
        {
            CustomerId = SeedCustomerId,
            CompanyName = SeedCompanyName,
            ContactName = SeedContactName,
            City = SeedCity,
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        Order order = new()
        {
            CustomerId = SeedCustomerId,
            OrderDate = SeedOrderDate.UtcDateTime,
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        Product product = new() { ProductName = "Test", Discontinued = false };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        db.OrderDetails.Add(new OrderDetail
        {
            OrderId = order.OrderId,
            ProductId = product.ProductId,
            UnitPrice = SeedOrderLineUnitPrice,
            Quantity = SeedOrderLineQuantity,
            Discount = SeedOrderLineDiscount,
            Order = order,
            Product = product,
        });
        await db.SaveChangesAsync();
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetCustomers_returns_summary_with_order_count()
    {
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.Customers);
        response.EnsureSuccessStatusCode();

        PagedResultDto<CustomerSummaryDto>? page =
            await response.Content.ReadFromJsonAsync<PagedResultDto<CustomerSummaryDto>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);
        Assert.Equal(SeedCustomerId, page.Items[0].CustomerId);
        Assert.Equal(SeedCompanyName, page.Items[0].CompanyName);
        Assert.Equal(SeedContactName, page.Items[0].ContactName);
        Assert.Equal(1, page.Items[0].OrderCount);
    }

    [Fact]
    public async Task GetCustomers_filters_by_contact_name()
    {
        HttpResponseMessage response = await _client.GetAsync(
            ApiRoutes.CustomersList($"name={Uri.EscapeDataString(SeedContactNameSearchTerm)}"));
        response.EnsureSuccessStatusCode();

        PagedResultDto<CustomerSummaryDto>? page =
            await response.Content.ReadFromJsonAsync<PagedResultDto<CustomerSummaryDto>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Single(page.Items);
        Assert.Equal(SeedCustomerId, page.Items[0].CustomerId);
    }

    [Fact]
    public async Task GetCustomers_returns_empty_when_no_match()
    {
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.CustomersList("name=ZZZNOMATCH999"));
        response.EnsureSuccessStatusCode();

        PagedResultDto<CustomerSummaryDto>? page =
            await response.Content.ReadFromJsonAsync<PagedResultDto<CustomerSummaryDto>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Equal(0, page.TotalCount);
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task GetCustomer_returns_profile()
    {
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.Customer(SeedCustomerId));
        response.EnsureSuccessStatusCode();

        CustomerDetailDto? body = await response.Content.ReadFromJsonAsync<CustomerDetailDto>(JsonOpts);

        Assert.NotNull(body);
        Assert.Equal(SeedCustomerId, body.CustomerId);
        Assert.Equal(SeedCompanyName, body.CompanyName);
        Assert.Equal(SeedContactName, body.ContactName);
    }

    [Fact]
    public async Task GetCustomerOrders_returns_totals_and_line_counts()
    {
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.CustomerOrders(SeedCustomerId));
        response.EnsureSuccessStatusCode();

        PagedResultDto<OrderHistoryItemDto>? page =
            await response.Content.ReadFromJsonAsync<PagedResultDto<OrderHistoryItemDto>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);

        OrderHistoryItemDto order = page.Items[0];
        Assert.Equal(1, order.ProductLineCount);
        Assert.Equal(ExpectedSeedOrderTotalValue, order.TotalValue);
    }

    [Fact]
    public async Task GetCustomer_returns_404_for_unknown_id()
    {
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.Customer("XXXXX"));
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetCustomers_returns_400_when_page_size_exceeds_max()
    {
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.CustomersList("pageSize=500"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.Equal(400, body.GetProperty("status").GetInt32());
        Assert.True(body.GetProperty("detail").GetString()?.Length > 0);
    }

    [Fact]
    public async Task GetCustomer_returns_400_when_id_has_invalid_characters()
    {
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.Customer("ALF KI"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
    }
}
