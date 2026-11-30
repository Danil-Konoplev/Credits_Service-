using CreditService.Domain.Entities;
using CreditService.Domain.Repositories.Abstractions;
using CreditService.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace CreditService.Infrastructure.Repositories.Implementations.EF;

public class EfLoanRepository(ApplicationDbContext context)
    : EfRepository<Loan, Guid>(context), ILoanRepository
{
    private readonly DbSet<Loan> _loans = context.Set<Loan>();

    public override async Task<IEnumerable<Loan>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
        => await (asNoTracking ? _loans.AsNoTracking() : _loans)
            .Include(l => l.Client)
            .Include(l => l.CreditLine)
            .ToListAsync(cancellationToken);

    // Для одобрения нужна кредитная линия вместе с банком (loan.CreditLine.Bank.ApproveLoan).
    public override Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _loans
            .Include(l => l.Client)
            .Include(l => l.CreditLine)
                .ThenInclude(cl => cl.Bank)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public async Task<IEnumerable<Loan>> GetByClientIdAsync(Guid clientId, CancellationToken cancellationToken)
        => await _loans
            .AsNoTracking()
            .Include(l => l.Client)
            .Include(l => l.CreditLine)
            .Where(l => l.Client.Id == clientId)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Loan>> GetByStatusAsync(LoanStatus status, CancellationToken cancellationToken)
        => await _loans
            .AsNoTracking()
            .Include(l => l.Client)
            .Include(l => l.CreditLine)
            .Where(l => l.Status == status)
            .ToListAsync(cancellationToken);
}
