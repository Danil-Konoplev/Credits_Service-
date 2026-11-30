using CreditService.Application.Models.Base;
using CreditService.Application.Models.CreditLine;

namespace CreditService.Application.Models.Bank;

public record class BankModel(Guid Id, string Name) : IModel<Guid>
{
    public IEnumerable<CreditLineModel> CreditLines { get; init; } = [];
}
