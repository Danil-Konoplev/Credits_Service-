using CreditService.Application.Models.Loan;

namespace CreditService.Application.Services.Abstractions;

public interface ILoansApplicationService
{
    Task<IEnumerable<LoanModel>> GetLoansAsync(CancellationToken cancellationToken);

    Task<LoanModel?> GetLoanByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IEnumerable<LoanModel>> GetLoansByClientIdAsync(Guid clientId, CancellationToken cancellationToken);

    Task<IEnumerable<LoanModel>> GetLoansByStatusAsync(string status, CancellationToken cancellationToken);
}
