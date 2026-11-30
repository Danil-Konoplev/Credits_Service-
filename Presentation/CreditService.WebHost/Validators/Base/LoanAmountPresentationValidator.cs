using CreditService.ValueObjects.Validators;
using FluentValidation;

namespace CreditService.WebHost.Validators.Base;

public class LoanAmountPresentationValidator : AbstractValidator<decimal>
{
    public LoanAmountPresentationValidator()
    {
        RuleFor(amount => amount)
            .InclusiveBetween(LoanAmountValidator.MinAmount, LoanAmountValidator.MaxAmount);
    }
}
