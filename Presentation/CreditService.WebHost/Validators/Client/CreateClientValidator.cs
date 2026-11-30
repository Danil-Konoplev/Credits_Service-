using CreditService.WebHost.Requests.Client;
using CreditService.WebHost.Validators.Base;
using FluentValidation;

namespace CreditService.WebHost.Validators.Client;

public class CreateClientValidator : AbstractValidator<CreateClientRequest>
{
    public CreateClientValidator()
    {
        RuleFor(client => client.FullName)
            .SetValidator(new FullNamePresentationValidator());

        RuleFor(client => client.PassportNumber)
            .SetValidator(new PassportNumberPresentationValidator());

        RuleFor(client => client.BirthDate)
            .LessThan(_ => DateTime.UtcNow.Date)
            .GreaterThan(new DateTime(1900, 1, 1))
            .WithMessage("Дата рождения должна быть в прошлом и не раньше 1900 года");
    }
}
