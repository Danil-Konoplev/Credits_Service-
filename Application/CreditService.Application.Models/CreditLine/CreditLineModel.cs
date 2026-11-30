using CreditService.Application.Models.Base;

namespace CreditService.Application.Models.CreditLine;

public record class CreditLineModel(
    Guid Id,
    Guid BankId,
    string Name,
    decimal MinAmount,
    decimal MaxAmount,
    decimal MinInterestRate,
    decimal MaxInterestRate,
    int MinTermMonths,
    int MaxTermMonths) : IModel<Guid>;
