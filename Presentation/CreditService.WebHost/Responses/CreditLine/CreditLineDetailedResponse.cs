namespace CreditService.WebHost.Responses.CreditLine;

public record class CreditLineDetailedResponse(
    Guid Id,
    Guid BankId,
    string Name,
    decimal MinAmount,
    decimal MaxAmount,
    decimal MinInterestRate,
    decimal MaxInterestRate,
    int MinTermMonths,
    int MaxTermMonths);
