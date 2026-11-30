using AutoMapper;
using CreditService.Application.Models.Loan;
using CreditService.Application.Services.Abstractions;
using CreditService.Domain.Repositories.Abstractions;
using CreditService.ValueObjects;

namespace CreditService.Application.Services;

/// <summary>
/// Сценарии кредитования. Бизнес-правила (переходы статусов, день платежа) проверяет Domain,
/// сервис только загружает сущности, вызывает доменный метод и сохраняет результат.
/// Доменные исключения не перехватываются — их превращает в HTTP-ответ ExceptionHandlingMiddleware.
/// </summary>
public class LendingApplicationService(
    IClientRepository clientRepository,
    ICreditLineRepository creditLineRepository,
    ILoanRepository loanRepository,
    IMapper mapper) : ILendingApplicationService
{
    public async Task<LoanModel?> ApplyForLoanAsync(ApplyForLoanModel loanInformation, CancellationToken cancellationToken = default)
    {
        var client = await clientRepository.GetByIdAsync(loanInformation.ClientId, cancellationToken);
        if (client is null)
            return null;

        var creditLine = await creditLineRepository.GetByIdAsync(loanInformation.CreditLineId, cancellationToken);
        if (creditLine is null)
            return null;

        var loan = client.ApplyForLoan(
            creditLine,
            new LoanAmount(loanInformation.Amount),
            new LoanTermMonths(loanInformation.TermMonths));

        var createdLoan = await loanRepository.AddAsync(loan, cancellationToken);
        return createdLoan is null ? null : mapper.Map<LoanModel>(createdLoan);
    }

    public async Task<LoanModel?> ApproveLoanAsync(ApproveLoanModel approveInformation, CancellationToken cancellationToken = default)
    {
        var loan = await loanRepository.GetByIdAsync(approveInformation.LoanId, cancellationToken);
        if (loan is null)
            return null;

        // Заявку одобряет банк, которому принадлежит кредитная линия.
        loan.CreditLine.Bank.ApproveLoan(
            loan,
            approveInformation.PaymentDayOfMonth,
            approveInformation.ApprovedAmount is null ? null : new LoanAmount(approveInformation.ApprovedAmount.Value),
            approveInformation.ApprovedRate is null ? null : new InterestRate(approveInformation.ApprovedRate.Value),
            approveInformation.ApprovedTermMonths is null ? null : new LoanTermMonths(approveInformation.ApprovedTermMonths.Value));

        await loanRepository.UpdateAsync(loan, cancellationToken);
        return mapper.Map<LoanModel>(loan);
    }

    public async Task<LoanModel?> RejectLoanAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await loanRepository.GetByIdAsync(loanId, cancellationToken);
        if (loan is null)
            return null;

        loan.CreditLine.Bank.RejectLoan(loan);

        await loanRepository.UpdateAsync(loan, cancellationToken);
        return mapper.Map<LoanModel>(loan);
    }

    public async Task<LoanModel?> ActivateLoanAsync(Guid loanId, CancellationToken cancellationToken = default)
    {
        var loan = await loanRepository.GetByIdAsync(loanId, cancellationToken);
        if (loan is null)
            return null;

        loan.Activate();

        await loanRepository.UpdateAsync(loan, cancellationToken);
        return mapper.Map<LoanModel>(loan);
    }
}
