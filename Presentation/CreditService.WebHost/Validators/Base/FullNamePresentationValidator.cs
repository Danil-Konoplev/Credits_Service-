using CreditService.ValueObjects.Validators;
using FluentValidation;

namespace CreditService.WebHost.Validators.Base;

public class FullNamePresentationValidator : AbstractValidator<string>
{
    public FullNamePresentationValidator()
    {
        RuleFor(fullName => fullName)
            .NotNull()
            .NotEmpty()
            .MinimumLength(FullNameValidator.MinLength)
            .MaximumLength(FullNameValidator.MaxLength);
    }
}
