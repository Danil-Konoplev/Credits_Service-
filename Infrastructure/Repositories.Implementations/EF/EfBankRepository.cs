using CreditService.Domain.Entities;
using CreditService.Domain.Repositories.Abstractions;
using CreditService.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace CreditService.Infrastructure.Repositories.Implementations.EF;

public class EfBankRepository(ApplicationDbContext context)
    : EfRepository<Bank, Guid>(context), IBankRepository
{
    private readonly DbSet<Bank> _banks = context.Set<Bank>();

    public override async Task<IEnumerable<Bank>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
        => await (asNoTracking ? _banks.AsNoTracking() : _banks)
            .Include(b => b.CreditLines)
            .ToListAsync(cancellationToken);

    public override Task<Bank?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _banks
            .Include(b => b.CreditLines)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public Task<Bank?> GetByNameAsync(string name, CancellationToken cancellationToken)
        => _banks
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Name == name, cancellationToken);
}
