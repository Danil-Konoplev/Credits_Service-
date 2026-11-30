using CreditService.Application.Models.Bank;

namespace CreditService.Application.Services.Abstractions;

public interface IBanksApplicationService
{
    Task<IEnumerable<BankModel>> GetBanksAsync(CancellationToken cancellationToken);

    Task<BankModel?> GetBankByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> IsNameTakenAsync(string name, CancellationToken cancellationToken);

    Task<BankModel?> CreateBankAsync(CreateBankModel bankInformation, CancellationToken cancellationToken);

    Task<bool> DeleteBankAsync(Guid id, CancellationToken cancellationToken);
}
