using CreditService.WebHost.Requests.Client;
using CreditService.WebHost.Validators.Base;
using FluentValidation;

namespace CreditService.WebHost.Validators.Client;

public class UpdateClientFullNameValidator : AbstractValidator<UpdateClientFullNameRequest>
{
    public UpdateClientFullNameValidator()
    {
        RuleFor(client => client.ClientId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(client => client.FullName)
            .SetValidator(new FullNamePresentationValidator());
    }
}
