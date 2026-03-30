namespace NorthwindTraders.Api.Validation;

public sealed class PagedListRequestValidator : AbstractValidator<PagedListRequest>
{
    public PagedListRequestValidator()
    {
        RuleSet("customerList", () =>
        {
            AddOptionalNameFilter(this);
            AddPagingAndSortRules(this);
            RuleFor(x => x.SortBy)
                .Must(CustomerListSort.IsAllowed)
                .WithMessage("SortBy must be one of: companyName, contactName, customerId, orderCount.");
        });

        RuleSet("productList", () =>
        {
            AddOptionalNameFilter(this);
            AddPagingAndSortRules(this);
            RuleFor(x => x.SortBy)
                .Must(ProductListSort.IsAllowed)
                .WithMessage(
                    "SortBy must be one of: productName, productId, categoryId, unitPrice, unitsInStock.");
        });

        RuleSet("customerOrders", () =>
        {
            RuleFor(x => x.Name)
                .Must(n => string.IsNullOrWhiteSpace(n))
                .WithMessage("The name parameter is not used for order history; omit it.");

            AddPagingAndSortRules(this);
            RuleFor(x => x.SortBy)
                .Must(CustomerOrdersListSort.IsAllowed)
                .WithMessage(
                    "SortBy must be one of: orderDate, orderId, totalValue, productLineCount.");
        });
    }

    private static void AddOptionalNameFilter(PagedListRequestValidator v)
    {
        v.RuleFor(x => x.Name)
            .Must(n => string.IsNullOrEmpty(n) || n.Length <= ValidationLimits.MaxNameFilterLength)
            .WithMessage(
                $"Name filter must be at most {ValidationLimits.MaxNameFilterLength} characters.");
    }

    private static void AddPagingAndSortRules(PagedListRequestValidator v)
    {
        v.RuleFor(x => x.Page)
            .InclusiveBetween(1, ValidationLimits.MaxPage)
            .WithMessage($"Page must be between 1 and {ValidationLimits.MaxPage}.");

        v.RuleFor(x => x.PageSize)
            .InclusiveBetween(1, ValidationLimits.MaxTake)
            .WithMessage($"Page size must be between 1 and {ValidationLimits.MaxTake}.");

        v.RuleFor(x => x.SortDir)
            .Must(d => string.IsNullOrWhiteSpace(d)
                || d.Equals("asc", StringComparison.OrdinalIgnoreCase)
                || d.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SortDir must be asc or desc.");
    }
}
