using CreditService.Domain.Entities;
using CreditService.Domain.Repositories.Abstractions;
using CreditService.Infrastructure.EntityFramework;
using CreditService.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CreditService.Infrastructure.Repositories.Implementations.EF;

public class EfClientRepository(ApplicationDbContext context)
    : EfRepository<Client, Guid>(context), IClientRepository
{
    private readonly DbSet<Client> _clients = context.Set<Client>();

    public override Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _clients
            .Include(c => c.Loans)
                .ThenInclude(l => l.CreditLine)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    // Value Object сравнивается через Equals: EF переводит это в WHERE "PassportNumber" = @p.
    public Task<Client?> GetByPassportNumberAsync(string passportNumber, CancellationToken cancellationToken)
        => _clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.PassportNumber.Equals(new PassportNumber(passportNumber)), cancellationToken);
}
