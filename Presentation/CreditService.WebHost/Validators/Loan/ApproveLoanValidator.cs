using CreditService.WebHost.Requests.Loan;
using CreditService.WebHost.Validators.Base;
using FluentValidation;

namespace CreditService.WebHost.Validators.Loan;

public class ApproveLoanValidator : AbstractValidator<ApproveLoanRequest>
{
    public ApproveLoanValidator()
    {
        RuleFor(loan => loan.LoanId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(loan => loan.PaymentDayOfMonth)
            .InclusiveBetween(1, 28);

        RuleFor(loan => loan.ApprovedAmount!.Value)
            .SetValidator(new LoanAmountPresentationValidator())
            .When(loan => loan.ApprovedAmount.HasValue);

        RuleFor(loan => loan.ApprovedRate!.Value)
            .SetValidator(new InterestRatePresentationValidator())
            .When(loan => loan.ApprovedRate.HasValue);

        RuleFor(loan => loan.ApprovedTermMonths!.Value)
            .SetValidator(new LoanTermMonthsPresentationValidator())
            .When(loan => loan.ApprovedTermMonths.HasValue);
    }
}
