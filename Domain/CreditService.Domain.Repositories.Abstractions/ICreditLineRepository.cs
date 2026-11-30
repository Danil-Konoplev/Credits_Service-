using CreditService.Domain.Entities;

namespace CreditService.Domain.Repositories.Abstractions;

public interface ICreditLineRepository : IRepository<CreditLine, Guid>
{
    Task<IEnumerable<CreditLine>> GetByBankIdAsync(Guid bankId, CancellationToken cancellationToken);
}
