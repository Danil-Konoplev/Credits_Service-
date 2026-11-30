using AutoMapper;
using CreditService.Application.Models.Loan;
using CreditService.Application.Services.Abstractions;
using CreditService.Domain.Entities;
using CreditService.Domain.Repositories.Abstractions;

namespace CreditService.Application.Services;

public class LoansApplicationService(ILoanRepository repository, IMapper mapper) : ILoansApplicationService
{
    public async Task<IEnumerable<LoanModel>> GetLoansAsync(CancellationToken cancellationToken = default)
        => (await repository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<LoanModel>);

    public async Task<LoanModel?> GetLoanByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var loan = await repository.GetByIdAsync(id, cancellationToken);
        return loan is null ? null : mapper.Map<LoanModel>(loan);
    }

    public async Task<IEnumerable<LoanModel>> GetLoansByClientIdAsync(Guid clientId, CancellationToken cancellationToken = default)
        => (await repository.GetByClientIdAsync(clientId, cancellationToken))
            .Select(mapper.Map<LoanModel>);

    public async Task<IEnumerable<LoanModel>> GetLoansByStatusAsync(string status, CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<LoanStatus>(status, ignoreCase: true, out var loanStatus))
            return [];

        return (await repository.GetByStatusAsync(loanStatus, cancellationToken))
            .Select(mapper.Map<LoanModel>);
    }
}
