namespace NorthwindTraders.Tests.Integration;

public sealed class ProductsApiIntegrationTests(TestingWebApplicationFactory factory)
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

        db.Products.AddRange(
            new Product
            {
                ProductName = "Chai",
                UnitPrice = 18.00m,
                UnitsInStock = 39,
                Discontinued = false,
            },
            new Product
            {
                ProductName = "Discontinued Item",
                UnitPrice = 10.00m,
                UnitsInStock = 5,
                Discontinued = true,
            });

        await db.SaveChangesAsync();
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetProducts_returns_only_active_products()
    {
        var response = await _client.GetAsync("/api/products?name=Chai");
        response.EnsureSuccessStatusCode();

        var page = await response.Content.ReadFromJsonAsync<PagedResultJson<ProductSummaryJson>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);
        Assert.Equal("Chai", page.Items[0].ProductName);
    }

    [Fact]
    public async Task GetProducts_returns_400_when_page_size_exceeds_max()
    {
        var response = await _client.GetAsync("/api/products?pageSize=500");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
