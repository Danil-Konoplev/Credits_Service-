namespace CreditService.WebHost.Responses.Loan;

public record class LoanDetailedResponse(
    Guid Id,
    Guid ClientId,
    Guid CreditLineId,
    decimal RequestedAmount,
    int RequestedTermMonths,
    decimal? ApprovedAmount,
    decimal? ApprovedRate,
    int? ApprovedTermMonths,
    string Status,
    DateTime ApplicationDate,
    DateTime? ApprovalDate,
    int? PaymentDayOfMonth);
