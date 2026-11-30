namespace CreditService.WebHost.Requests.Loan;

/// <summary>Действие над заявкой без дополнительных данных (отказ, активация).</summary>
public record class LoanActionRequest(Guid LoanId);
