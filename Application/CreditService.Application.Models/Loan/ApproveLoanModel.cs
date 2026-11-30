namespace CreditService.Application.Models.Loan;

/// <summary>
/// Банк одобряет заявку. Если сумма, ставка или срок не указаны,
/// берутся запрошенные клиентом значения (ставка — минимальная по кредитной линии).
/// </summary>
public record class ApproveLoanModel(
    Guid LoanId,
    int PaymentDayOfMonth,
    decimal? ApprovedAmount,
    decimal? ApprovedRate,
    int? ApprovedTermMonths);
