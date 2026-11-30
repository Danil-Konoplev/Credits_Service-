using CreditService.WebHost.Requests.Bank;
using CreditService.WebHost.Validators.Base;
using FluentValidation;

namespace CreditService.WebHost.Validators.Bank;

public class CreateBankValidator : AbstractValidator<CreateBankRequest>
{
    public CreateBankValidator()
    {
        RuleFor(bank => bank.Name)
            .SetValidator(new NamePresentationValidator(200));
    }
}
