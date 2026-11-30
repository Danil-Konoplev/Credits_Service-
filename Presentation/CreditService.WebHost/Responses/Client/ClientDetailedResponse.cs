using CreditService.WebHost.Responses.Loan;

namespace CreditService.WebHost.Responses.Client;

public record class ClientDetailedResponse(
    Guid Id,
    string FullName,
    string PassportNumber,
    DateTime BirthDate,
    IEnumerable<LoanShortResponse> Loans);
