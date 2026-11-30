using CreditService.ValueObjects.Validators;
using FluentValidation;

namespace CreditService.WebHost.Validators.Base;

public class InterestRatePresentationValidator : AbstractValidator<decimal>
{
    public InterestRatePresentationValidator()
    {
        RuleFor(rate => rate)
            .InclusiveBetween(InterestRateValidator.MinRate, InterestRateValidator.MaxRate);
    }
}
