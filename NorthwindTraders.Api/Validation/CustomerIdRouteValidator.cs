namespace NorthwindTraders.Api.Validation;

public sealed class CustomerIdRouteValidator : AbstractValidator<string>
{
    public CustomerIdRouteValidator()
    {
        RuleFor(x => x)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Customer id is required.")
            .Must(id => id.Trim().Length <= ValidationLimits.MaxCustomerIdLength)
            .WithMessage("Customer id is too long.")
            .Must(id => id.Trim().All(static c => char.IsLetterOrDigit(c) || c is '-' or '_'))
            .WithMessage("Customer id may only contain letters, digits, hyphen, or underscore.");
    }
}
