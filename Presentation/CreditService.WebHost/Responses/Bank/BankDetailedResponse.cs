using CreditService.WebHost.Responses.CreditLine;

namespace CreditService.WebHost.Responses.Bank;

public record class BankDetailedResponse(Guid Id, string Name, IEnumerable<CreditLineShortResponse> CreditLines);
