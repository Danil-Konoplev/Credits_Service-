using CreditService.Application.Models.Base;

namespace CreditService.Application.Models.Loan;

/// <summary>Клиент подаёт заявку на кредит по выбранной кредитной линии.</summary>
public record class ApplyForLoanModel(Guid ClientId, Guid CreditLineId, decimal Amount, int TermMonths) : ICreateModel;
