using CreditService.Application.Models.Base;

namespace CreditService.Application.Models.Loan;

public record class LoanModel(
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
    int? PaymentDayOfMonth) : IModel<Guid>;
