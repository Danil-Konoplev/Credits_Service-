namespace CreditService.WebHost.Requests.Loan;

public record class ApplyForLoanRequest(Guid ClientId, Guid CreditLineId, decimal Amount, int TermMonths);
