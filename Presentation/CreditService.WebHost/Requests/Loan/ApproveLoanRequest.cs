namespace CreditService.WebHost.Requests.Loan;

public record class ApproveLoanRequest(
    Guid LoanId,
    int PaymentDayOfMonth,
    decimal? ApprovedAmount,
    decimal? ApprovedRate,
    int? ApprovedTermMonths);
