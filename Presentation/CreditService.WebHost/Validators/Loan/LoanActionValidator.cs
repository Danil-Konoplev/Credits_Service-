using CreditService.WebHost.Requests.Loan;
using CreditService.WebHost.Validators.Base;
using FluentValidation;

namespace CreditService.WebHost.Validators.Loan;

public class LoanActionValidator : AbstractValidator<LoanActionRequest>
{
    public LoanActionValidator()
    {
        RuleFor(loan => loan.LoanId)
            .SetValidator(new GuidPresentationValidator());
    }
}
