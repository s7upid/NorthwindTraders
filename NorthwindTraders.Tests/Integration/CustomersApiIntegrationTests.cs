namespace NorthwindTraders.Tests.Integration;

public sealed class CustomersApiIntegrationTests(TestingWebApplicationFactory factory)
    : IClassFixture<TestingWebApplicationFactory>, IAsyncLifetime
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _client = factory.CreateClient();
    private readonly TestingWebApplicationFactory _factory = factory;

    public async Task InitializeAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NorthwindContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();

        var customer = new Customer
        {
            CustomerId = "ALFKI",
            CompanyName = "Alfreds Futterkiste",
            ContactName = "Maria Anders",
            City = "Berlin",
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        var order = new Order
        {
            CustomerId = "ALFKI",
            OrderDate = new DateTime(2024, 6, 15, 12, 0, 0, DateTimeKind.Utc),
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var product = new Product { ProductName = "Test", Discontinued = false };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        db.OrderDetails.Add(new OrderDetail
        {
            OrderId = order.OrderId,
            ProductId = product.ProductId,
            UnitPrice = 34.80m,
            Quantity = 2,
            Discount = 0.05f,
            Order = order,
            Product = product,
        });
        await db.SaveChangesAsync();
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetCustomers_returns_summary_with_order_count()
    {
        var response = await _client.GetAsync("/api/customers");
        response.EnsureSuccessStatusCode();

        var page = await response.Content.ReadFromJsonAsync<PagedResultJson<CustomerSummaryJson>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);
        Assert.Equal("ALFKI", page.Items[0].CustomerId);
        Assert.Equal("Alfreds Futterkiste", page.Items[0].CompanyName);
        Assert.Equal("Maria Anders", page.Items[0].ContactName);
        Assert.Equal(1, page.Items[0].OrderCount);
    }

    [Fact]
    public async Task GetCustomers_filters_by_contact_name()
    {
        var response = await _client.GetAsync("/api/customers?name=Maria");
        response.EnsureSuccessStatusCode();

        var page = await response.Content.ReadFromJsonAsync<PagedResultJson<CustomerSummaryJson>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Single(page.Items);
        Assert.Equal("ALFKI", page.Items[0].CustomerId);
    }

    [Fact]
    public async Task GetCustomers_returns_empty_when_no_match()
    {
        var response = await _client.GetAsync("/api/customers?name=ZZZNOMATCH999");
        response.EnsureSuccessStatusCode();

        var page = await response.Content.ReadFromJsonAsync<PagedResultJson<CustomerSummaryJson>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Equal(0, page.TotalCount);
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task GetCustomer_returns_profile()
    {
        var response = await _client.GetAsync("/api/customers/ALFKI");
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<CustomerDetailJson>(JsonOpts);

        Assert.NotNull(body);
        Assert.Equal("ALFKI", body.CustomerId);
        Assert.Equal("Alfreds Futterkiste", body.CompanyName);
        Assert.Equal("Maria Anders", body.ContactName);
    }

    [Fact]
    public async Task GetCustomerOrders_returns_totals_and_line_counts()
    {
        var response = await _client.GetAsync("/api/customers/ALFKI/orders");
        response.EnsureSuccessStatusCode();

        var page = await response.Content.ReadFromJsonAsync<PagedResultJson<OrderHistoryJson>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);

        var order = page.Items[0];
        Assert.Equal(1, order.ProductLineCount);
        Assert.Equal(34.80m * 2 * (1m - 0.05m), order.TotalValue);
    }

    [Fact]
    public async Task GetCustomer_returns_404_for_unknown_id()
    {
        var response = await _client.GetAsync("/api/customers/XXXXX");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetCustomers_returns_400_when_page_size_exceeds_max()
    {
        var response = await _client.GetAsync("/api/customers?pageSize=500");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.True(body.GetProperty("message").GetString()?.Length > 0);
    }

    [Fact]
    public async Task GetCustomer_returns_400_when_id_has_invalid_characters()
    {
        var response = await _client.GetAsync("/api/customers/ALF%20KI");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
    }
}
