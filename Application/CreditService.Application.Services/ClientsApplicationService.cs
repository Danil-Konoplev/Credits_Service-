using AutoMapper;
using CreditService.Application.Models.Client;
using CreditService.Application.Services.Abstractions;
using CreditService.Domain.Entities;
using CreditService.Domain.Repositories.Abstractions;
using CreditService.ValueObjects;

namespace CreditService.Application.Services;

public class ClientsApplicationService(IClientRepository repository, IMapper mapper) : IClientsApplicationService
{
    public async Task<IEnumerable<ClientModel>> GetClientsAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<ClientModel>);

    public async Task<ClientModel?> GetClientByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var client = await repository.GetByIdAsync(id, cancellationToken);
        return client is null ? null : mapper.Map<ClientModel>(client);
    }

    public async Task<ClientModel?> GetClientByPassportNumberAsync(string passportNumber, CancellationToken cancellationToken = default)
    {
        var client = await repository.GetByPassportNumberAsync(passportNumber, cancellationToken);
        return client is null ? null : mapper.Map<ClientModel>(client);
    }

    public async Task<ClientModel?> CreateClientAsync(CreateClientModel clientInformation, CancellationToken cancellationToken = default)
    {
        Client client = new(
            new FullName(clientInformation.FullName),
            new PassportNumber(clientInformation.PassportNumber),
            DateTime.SpecifyKind(clientInformation.BirthDate, DateTimeKind.Utc));

        var createdClient = await repository.AddAsync(client, cancellationToken);
        return createdClient is null ? null : mapper.Map<ClientModel>(createdClient);
    }

    public async Task<ClientModel?> UpdateFullNameAsync(UpdateClientFullNameModel clientInformation, CancellationToken cancellationToken = default)
    {
        var client = await repository.GetByIdAsync(clientInformation.ClientId, cancellationToken);
        if (client is null)
            return null;

        if (client.UpdateFullName(new FullName(clientInformation.FullName)))
            await repository.UpdateAsync(client, cancellationToken);

        return mapper.Map<ClientModel>(client);
    }

    public async Task<bool> DeleteClientAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var client = await repository.GetByIdAsync(id, cancellationToken);
        return client is null ? false : await repository.DeleteAsync(client, cancellationToken);
    }
}
