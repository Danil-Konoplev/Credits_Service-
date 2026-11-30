using FluentValidation;

namespace CreditService.WebHost.Validators.Base;

/// <summary>Название банка или кредитной линии (в БД: до 200 и до 300 символов).</summary>
public class NamePresentationValidator : AbstractValidator<string>
{
    public NamePresentationValidator(int maxLength)
    {
        RuleFor(name => name)
            .NotNull()
            .NotEmpty()
            .MaximumLength(maxLength);
    }
}
