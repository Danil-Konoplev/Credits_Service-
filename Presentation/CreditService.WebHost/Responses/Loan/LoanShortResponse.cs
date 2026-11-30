namespace CreditService.WebHost.Responses.Loan;

public record class LoanShortResponse(Guid Id, decimal RequestedAmount, int RequestedTermMonths, string Status);
