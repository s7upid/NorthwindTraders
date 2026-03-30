namespace NorthwindTraders.Api.Validation;

public static class ValidationLimits
{
    public const int MaxNameFilterLength = 80;
    public const int MaxCustomerIdLength = 32;
    public const int MaxTake = 100;

    public const int DefaultPage = 1;
    public const int DefaultPageSize = 100;
    public const int MaxPage = 10_000;
}
