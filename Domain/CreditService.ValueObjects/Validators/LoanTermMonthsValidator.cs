using CreditService.ValueObjects.Base;
using CreditService.ValueObjects.Exceptions;

namespace CreditService.ValueObjects.Validators;

public class LoanTermMonthsValidator : IValidator<int>
{
    public const int MinTerm = 1;
    public const int MaxTerm = 360;

    public void Validate(int value)
    {
        if (value < MinTerm || value > MaxTerm)
            throw new ArgumentOutOfRangeValueException(nameof(LoanTermMonths), value, MinTerm, MaxTerm);
    }
}

