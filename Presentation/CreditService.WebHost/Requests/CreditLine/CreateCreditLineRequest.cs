namespace CreditService.WebHost.Requests.CreditLine;

public record class CreateCreditLineRequest(
    Guid BankId,
    string Name,
    decimal MinAmount,
    decimal MaxAmount,
    decimal MinInterestRate,
    decimal MaxInterestRate,
    int MinTermMonths,
    int MaxTermMonths);
