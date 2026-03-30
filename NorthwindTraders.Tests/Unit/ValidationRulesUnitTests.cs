using FluentValidation;
using FluentValidation.Results;
using NorthwindTraders.Api.Models.Requests;
using NorthwindTraders.Api.Validation;

namespace NorthwindTraders.Tests.Unit;

public sealed class ValidationRulesUnitTests
{
    [Fact]
    public void CustomerList_rules_reject_page_size_above_limit()
    {
        PagedListRequestValidator validator = new PagedListRequestValidator();
        PagedListRequest request = new PagedListRequest
        {
            Page = 1,
            PageSize = ValidationLimits.MaxTake + 1,
            SortBy = "companyName",
        };

        ValidationResult result = validator.Validate(request, opts => opts.IncludeRuleSets("customerList"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(PagedListRequest.PageSize));
    }

    [Fact]
    public void CustomerList_rules_accept_valid_sort_direction()
    {
        PagedListRequestValidator validator = new PagedListRequestValidator();
        PagedListRequest request = new PagedListRequest
        {
            Page = 1,
            PageSize = 25,
            SortBy = "companyName",
            SortDir = "DESC",
        };

        ValidationResult result = validator.Validate(request, opts => opts.IncludeRuleSets("customerList"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CustomerId_rules_reject_invalid_characters()
    {
        CustomerIdRouteValidator validator = new CustomerIdRouteValidator();

        ValidationResult result = validator.Validate("ALF KI");

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("may only contain", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void CustomerId_rules_accept_trimmed_alphanumeric_dash_underscore()
    {
        CustomerIdRouteValidator validator = new CustomerIdRouteValidator();

        ValidationResult result = validator.Validate("  ALF-KI_123  ");

        Assert.True(result.IsValid);
    }
}
