using CreditService.WebHost.Requests.Loan;
using CreditService.WebHost.Validators.Base;
using FluentValidation;

namespace CreditService.WebHost.Validators.Loan;

public class ApplyForLoanValidator : AbstractValidator<ApplyForLoanRequest>
{
    public ApplyForLoanValidator()
    {
        RuleFor(loan => loan.ClientId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(loan => loan.CreditLineId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(loan => loan.Amount)
            .SetValidator(new LoanAmountPresentationValidator());

        RuleFor(loan => loan.TermMonths)
            .SetValidator(new LoanTermMonthsPresentationValidator());
    }
}
