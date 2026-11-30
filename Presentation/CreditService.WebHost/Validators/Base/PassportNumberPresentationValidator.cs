using CreditService.ValueObjects.Validators;
using FluentValidation;

namespace CreditService.WebHost.Validators.Base;

public class PassportNumberPresentationValidator : AbstractValidator<string>
{
    public PassportNumberPresentationValidator()
    {
        RuleFor(passport => passport)
            .NotNull()
            .NotEmpty()
            .Matches(PassportNumberValidator.PATTERN)
            .WithMessage("Номер паспорта должен быть в формате \"XXXX XXXXXX\" (4 цифры, пробел, 6 цифр)");
    }
}
