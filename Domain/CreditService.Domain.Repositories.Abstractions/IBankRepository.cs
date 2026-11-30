using CreditService.Domain.Entities;

namespace CreditService.Domain.Repositories.Abstractions;

public interface IBankRepository : IRepository<Bank, Guid>
{
    Task<Bank?> GetByNameAsync(string name, CancellationToken cancellationToken);
}
