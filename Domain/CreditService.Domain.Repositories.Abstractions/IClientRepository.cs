using CreditService.Domain.Entities;

namespace CreditService.Domain.Repositories.Abstractions;

public interface IClientRepository : IRepository<Client, Guid>
{
    Task<Client?> GetByPassportNumberAsync(string passportNumber, CancellationToken cancellationToken);
}
