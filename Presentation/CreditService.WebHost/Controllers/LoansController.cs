using AutoMapper;
using CreditService.Application.Models.Loan;
using CreditService.Application.Services.Abstractions;
using CreditService.WebHost.Requests.Loan;
using CreditService.WebHost.Responses;
using CreditService.WebHost.Responses.Loan;
using Microsoft.AspNetCore.Mvc;

namespace CreditService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class LoansController(ILoansApplicationService loansApplicationService,
                             ILendingApplicationService lendingApplicationService,
                             IClientsApplicationService clientsApplicationService,
                             ICreditLinesApplicationService creditLinesApplicationService,
                             IMapper mapper) : ControllerBase
{
    /// <summary>Получить все кредиты.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<LoanShortResponse>))]
    public async Task<IActionResult> GetAllLoans(CancellationToken cancellationToken)
    {
        var loans = await loansApplicationService.GetLoansAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<LoanShortResponse>>(loans));
    }

    /// <summary>Получить кредит по id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetLoanById(Guid id, CancellationToken cancellationToken)
    {
        var loan = await loansApplicationService.GetLoanByIdAsync(id, cancellationToken);
        if (loan is null)
            return NotFound($"Loan with id:{id} not found");
        return Ok(mapper.Map<LoanDetailedResponse>(loan));
    }

    /// <summary>Получить кредиты по статусу: Pending, Approved, Rejected, Active, Closed.</summary>
    [HttpGet("by-status/{status}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<LoanShortResponse>))]
    public async Task<IActionResult> GetLoansByStatus(string status, CancellationToken cancellationToken)
    {
        var loans = await loansApplicationService.GetLoansByStatusAsync(status, cancellationToken);
        return Ok(mapper.Map<IEnumerable<LoanShortResponse>>(loans));
    }

    /// <summary>Клиент подаёт заявку на кредит.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(LoanDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> ApplyForLoan(ApplyForLoanRequest request, CancellationToken cancellationToken)
    {
        if (await clientsApplicationService.GetClientByIdAsync(request.ClientId, cancellationToken) is null)
            return NotFound($"Client with id:{request.ClientId} not found");

        if (await creditLinesApplicationService.GetCreditLineByIdAsync(request.CreditLineId, cancellationToken) is null)
            return NotFound($"Credit line with id:{request.CreditLineId} not found");

        var loan = await lendingApplicationService.ApplyForLoanAsync(
            mapper.Map<ApplyForLoanModel>(request), cancellationToken);
        if (loan is null)
            return BadRequest("Loan can not be created");

        var loanResponse = mapper.Map<LoanDetailedResponse>(loan);
        return CreatedAtAction(nameof(GetLoanById), new { loanResponse.Id }, loanResponse);
    }

    /// <summary>Банк одобряет заявку (сумма, ставка и срок необязательны — по умолчанию запрошенные).</summary>
    [HttpPost("approve")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> ApproveLoan(ApproveLoanRequest request, CancellationToken cancellationToken)
    {
        var loan = await lendingApplicationService.ApproveLoanAsync(
            mapper.Map<ApproveLoanModel>(request), cancellationToken);
        if (loan is null)
            return NotFound($"Loan with id:{request.LoanId} not found");
        return Ok(mapper.Map<LoanDetailedResponse>(loan));
    }

    /// <summary>Банк отклоняет заявку.</summary>
    [HttpPost("reject")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> RejectLoan(LoanActionRequest request, CancellationToken cancellationToken)
    {
        var loan = await lendingApplicationService.RejectLoanAsync(request.LoanId, cancellationToken);
        if (loan is null)
            return NotFound($"Loan with id:{request.LoanId} not found");
        return Ok(mapper.Map<LoanDetailedResponse>(loan));
    }

    /// <summary>Выдать одобренный кредит (статус Approved → Active).</summary>
    [HttpPost("activate")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(LoanDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> ActivateLoan(LoanActionRequest request, CancellationToken cancellationToken)
    {
        var loan = await lendingApplicationService.ActivateLoanAsync(request.LoanId, cancellationToken);
        if (loan is null)
            return NotFound($"Loan with id:{request.LoanId} not found");
        return Ok(mapper.Map<LoanDetailedResponse>(loan));
    }
}
