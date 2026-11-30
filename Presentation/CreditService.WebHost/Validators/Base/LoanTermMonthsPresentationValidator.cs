using CreditService.ValueObjects.Validators;
using FluentValidation;

namespace CreditService.WebHost.Validators.Base;

public class LoanTermMonthsPresentationValidator : AbstractValidator<int>
{
    public LoanTermMonthsPresentationValidator()
    {
        RuleFor(term => term)
            .InclusiveBetween(LoanTermMonthsValidator.MinTerm, LoanTermMonthsValidator.MaxTerm);
    }
}
