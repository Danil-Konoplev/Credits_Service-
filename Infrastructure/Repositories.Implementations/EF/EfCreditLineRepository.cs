using CreditService.Domain.Entities;
using CreditService.Domain.Repositories.Abstractions;
using CreditService.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace CreditService.Infrastructure.Repositories.Implementations.EF;

public class EfCreditLineRepository(ApplicationDbContext context)
    : EfRepository<CreditLine, Guid>(context), ICreditLineRepository
{
    private readonly DbSet<CreditLine> _creditLines = context.Set<CreditLine>();

    public override async Task<IEnumerable<CreditLine>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
        => await (asNoTracking ? _creditLines.AsNoTracking() : _creditLines)
            .Include(cl => cl.Bank)
            .ToListAsync(cancellationToken);

    public override Task<CreditLine?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _creditLines
            .Include(cl => cl.Bank)
            .FirstOrDefaultAsync(cl => cl.Id == id, cancellationToken);

    public async Task<IEnumerable<CreditLine>> GetByBankIdAsync(Guid bankId, CancellationToken cancellationToken)
        => await _creditLines
            .AsNoTracking()
            .Include(cl => cl.Bank)
            .Where(cl => cl.Bank.Id == bankId)
            .ToListAsync(cancellationToken);
}
