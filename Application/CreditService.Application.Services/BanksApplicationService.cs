using AutoMapper;
using CreditService.Application.Models.Bank;
using CreditService.Application.Services.Abstractions;
using CreditService.Domain.Entities;
using CreditService.Domain.Repositories.Abstractions;

namespace CreditService.Application.Services;

public class BanksApplicationService(IBankRepository repository, IMapper mapper) : IBanksApplicationService
{
    public async Task<IEnumerable<BankModel>> GetBanksAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken))
            .Select(mapper.Map<BankModel>);

    public async Task<BankModel?> GetBankByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bank = await repository.GetByIdAsync(id, cancellationToken);
        return bank is null ? null : mapper.Map<BankModel>(bank);
    }

    public async Task<bool> IsNameTakenAsync(string name, CancellationToken cancellationToken = default)
        => await repository.GetByNameAsync(name, cancellationToken) is not null;

    public async Task<BankModel?> CreateBankAsync(CreateBankModel bankInformation, CancellationToken cancellationToken = default)
    {
        Bank bank = new(bankInformation.Name);

        var createdBank = await repository.AddAsync(bank, cancellationToken);
        return createdBank is null ? null : mapper.Map<BankModel>(createdBank);
    }

    public async Task<bool> DeleteBankAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var bank = await repository.GetByIdAsync(id, cancellationToken);
        return bank is null ? false : await repository.DeleteAsync(bank, cancellationToken);
    }
}
