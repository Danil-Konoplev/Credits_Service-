using CreditService.Application.Models.Base;
using CreditService.Application.Models.Loan;

namespace CreditService.Application.Models.Client;

public record class ClientModel(
    Guid Id,
    string FullName,
    string PassportNumber,
    DateTime BirthDate) : IModel<Guid>
{
    public IEnumerable<LoanModel> Loans { get; init; } = [];
}
