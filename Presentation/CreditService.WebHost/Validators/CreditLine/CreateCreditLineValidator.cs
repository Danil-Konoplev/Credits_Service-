using CreditService.WebHost.Requests.CreditLine;
using CreditService.WebHost.Validators.Base;
using FluentValidation;

namespace CreditService.WebHost.Validators.CreditLine;

public class CreateCreditLineValidator : AbstractValidator<CreateCreditLineRequest>
{
    public CreateCreditLineValidator()
    {
        RuleFor(creditLine => creditLine.BankId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(creditLine => creditLine.Name)
            .SetValidator(new NamePresentationValidator(300));

        RuleFor(creditLine => creditLine.MinAmount)
            .SetValidator(new LoanAmountPresentationValidator());

        RuleFor(creditLine => creditLine.MaxAmount)
            .SetValidator(new LoanAmountPresentationValidator())
            .GreaterThanOrEqualTo(creditLine => creditLine.MinAmount);

        RuleFor(creditLine => creditLine.MinInterestRate)
            .SetValidator(new InterestRatePresentationValidator());

        RuleFor(creditLine => creditLine.MaxInterestRate)
            .SetValidator(new InterestRatePresentationValidator())
            .GreaterThanOrEqualTo(creditLine => creditLine.MinInterestRate);

        RuleFor(creditLine => creditLine.MinTermMonths)
            .SetValidator(new LoanTermMonthsPresentationValidator());

        RuleFor(creditLine => creditLine.MaxTermMonths)
            .SetValidator(new LoanTermMonthsPresentationValidator())
            .GreaterThanOrEqualTo(creditLine => creditLine.MinTermMonths);
    }
}
