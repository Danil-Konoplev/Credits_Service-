using CreditService.Application.Models.Client;

namespace CreditService.Application.Services.Abstractions;

public interface IClientsApplicationService
{
    Task<IEnumerable<ClientModel>> GetClientsAsync(CancellationToken cancellationToken);

    Task<ClientModel?> GetClientByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<ClientModel?> GetClientByPassportNumberAsync(string passportNumber, CancellationToken cancellationToken);

    Task<ClientModel?> CreateClientAsync(CreateClientModel clientInformation, CancellationToken cancellationToken);

    Task<ClientModel?> UpdateFullNameAsync(UpdateClientFullNameModel clientInformation, CancellationToken cancellationToken);

    Task<bool> DeleteClientAsync(Guid id, CancellationToken cancellationToken);
}
