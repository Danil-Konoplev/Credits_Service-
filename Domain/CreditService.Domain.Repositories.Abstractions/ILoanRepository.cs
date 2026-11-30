using CreditService.Domain.Entities;

namespace CreditService.Domain.Repositories.Abstractions;

public interface ILoanRepository : IRepository<Loan, Guid>
{
    Task<IEnumerable<Loan>> GetByClientIdAsync(Guid clientId, CancellationToken cancellationToken);
    Task<IEnumerable<Loan>> GetByStatusAsync(LoanStatus status, CancellationToken cancellationToken);
}
