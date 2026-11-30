using AutoMapper;
using CreditService.Application.Models.CreditLine;
using CreditService.Application.Services.Abstractions;
using CreditService.Domain.Entities;
using CreditService.Domain.Repositories.Abstractions;
using CreditService.ValueObjects;

namespace CreditService.Application.Services;

public class CreditLinesApplicationService(
    ICreditLineRepository creditLineRepository,
    IBankRepository bankRepository,
    IMapper mapper) : ICreditLinesApplicationService
{
    public async Task<IEnumerable<CreditLineModel>> GetCreditLinesAsync(CancellationToken cancellationToken = default)
        => (await creditLineRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<CreditLineModel>);

    public async Task<CreditLineModel?> GetCreditLineByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var creditLine = await creditLineRepository.GetByIdAsync(id, cancellationToken);
        return creditLine is null ? null : mapper.Map<CreditLineModel>(creditLine);
    }

    public async Task<IEnumerable<CreditLineModel>> GetCreditLinesByBankIdAsync(Guid bankId, CancellationToken cancellationToken = default)
        => (await creditLineRepository.GetByBankIdAsync(bankId, cancellationToken))
            .Select(mapper.Map<CreditLineModel>);

    public async Task<CreditLineModel?> CreateCreditLineAsync(CreateCreditLineModel creditLineInformation, CancellationToken cancellationToken = default)
    {
        var bank = await bankRepository.GetByIdAsync(creditLineInformation.BankId, cancellationToken);
        if (bank is null)
            return null;

        CreditLine creditLine = new(
            bank,
            creditLineInformation.Name,
            new LoanAmount(creditLineInformation.MinAmount),
            new LoanAmount(creditLineInformation.MaxAmount),
            new InterestRate(creditLineInformation.MinInterestRate),
            new InterestRate(creditLineInformation.MaxInterestRate),
            new LoanTermMonths(creditLineInformation.MinTermMonths),
            new LoanTermMonths(creditLineInformation.MaxTermMonths));

        bank.AddCreditLine(creditLine);

        var createdCreditLine = await creditLineRepository.AddAsync(creditLine, cancellationToken);
        return createdCreditLine is null ? null : mapper.Map<CreditLineModel>(createdCreditLine);
    }
}
