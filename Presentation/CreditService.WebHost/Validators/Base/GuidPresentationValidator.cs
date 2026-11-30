using FluentValidation;

namespace CreditService.WebHost.Validators.Base;

public class GuidPresentationValidator : AbstractValidator<Guid>
{
    public GuidPresentationValidator()
    {
        RuleFor(x => x)
            .NotEmpty();
    }
}
