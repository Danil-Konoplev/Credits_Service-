using CreditService.Application.Models.Loan;

namespace CreditService.Application.Services.Abstractions;

/// <summary>
/// Use cases кредитования: подача заявки клиентом и её рассмотрение банком.
/// null в ответе — клиент, кредитная линия или заявка не найдены.
/// </summary>
public interface ILendingApplicationService
{
    Task<LoanModel?> ApplyForLoanAsync(ApplyForLoanModel loanInformation, CancellationToken cancellationToken);

    Task<LoanModel?> ApproveLoanAsync(ApproveLoanModel approveInformation, CancellationToken cancellationToken);

    Task<LoanModel?> RejectLoanAsync(Guid loanId, CancellationToken cancellationToken);

    Task<LoanModel?> ActivateLoanAsync(Guid loanId, CancellationToken cancellationToken);
}
