namespace NorthwindTraders.Tests.Integration;

public sealed class ProductsApiIntegrationTests(TestingWebApplicationFactory factory)
    : IClassFixture<TestingWebApplicationFactory>, IAsyncLifetime
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _client = factory.CreateClient();
    private readonly TestingWebApplicationFactory _factory = factory;

    public async Task InitializeAsync()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        NorthwindContext db = scope.ServiceProvider.GetRequiredService<NorthwindContext>();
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
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.ProductsList("name=Chai"));
        response.EnsureSuccessStatusCode();

        PagedResultDto<ProductSummaryDto>? page =
            await response.Content.ReadFromJsonAsync<PagedResultDto<ProductSummaryDto>>(JsonOpts);

        Assert.NotNull(page);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);
        Assert.Equal("Chai", page.Items[0].ProductName);
    }

    [Fact]
    public async Task GetProducts_returns_400_when_page_size_exceeds_max()
    {
        HttpResponseMessage response = await _client.GetAsync(ApiRoutes.ProductsList("pageSize=500"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
