using CreditService.Application.Models.CreditLine;

namespace CreditService.Application.Services.Abstractions;

public interface ICreditLinesApplicationService
{
    Task<IEnumerable<CreditLineModel>> GetCreditLinesAsync(CancellationToken cancellationToken);

    Task<CreditLineModel?> GetCreditLineByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IEnumerable<CreditLineModel>> GetCreditLinesByBankIdAsync(Guid bankId, CancellationToken cancellationToken);

    /// <summary>Банк открывает новую кредитную линию. null — банк не найден.</summary>
    Task<CreditLineModel?> CreateCreditLineAsync(CreateCreditLineModel creditLineInformation, CancellationToken cancellationToken);
}
