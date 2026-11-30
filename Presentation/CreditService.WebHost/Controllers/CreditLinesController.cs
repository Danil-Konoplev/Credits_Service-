using AutoMapper;
using CreditService.Application.Models.CreditLine;
using CreditService.Application.Services.Abstractions;
using CreditService.WebHost.Requests.CreditLine;
using CreditService.WebHost.Responses.CreditLine;
using Microsoft.AspNetCore.Mvc;

namespace CreditService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CreditLinesController(ICreditLinesApplicationService creditLinesApplicationService,
                                   IBanksApplicationService banksApplicationService,
                                   IMapper mapper) : ControllerBase
{
    /// <summary>Получить все кредитные линии.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CreditLineShortResponse>))]
    public async Task<IActionResult> GetAllCreditLines(CancellationToken cancellationToken)
    {
        var creditLines = await creditLinesApplicationService.GetCreditLinesAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<CreditLineShortResponse>>(creditLines));
    }

    /// <summary>Получить кредитную линию по id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreditLineDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetCreditLineById(Guid id, CancellationToken cancellationToken)
    {
        var creditLine = await creditLinesApplicationService.GetCreditLineByIdAsync(id, cancellationToken);
        if (creditLine is null)
            return NotFound($"Credit line with id:{id} not found");
        return Ok(mapper.Map<CreditLineDetailedResponse>(creditLine));
    }

    /// <summary>Банк открывает новую кредитную линию.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CreditLineDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> CreateCreditLine(CreateCreditLineRequest request, CancellationToken cancellationToken)
    {
        if (await banksApplicationService.GetBankByIdAsync(request.BankId, cancellationToken) is null)
            return NotFound($"Bank with id:{request.BankId} not found");

        var creditLine = mapper.Map<CreateCreditLineModel>(request);
        var createdCreditLine = await creditLinesApplicationService.CreateCreditLineAsync(creditLine, cancellationToken);
        if (createdCreditLine is null)
            return BadRequest("Credit line can not be created");

        var creditLineResponse = mapper.Map<CreditLineDetailedResponse>(createdCreditLine);
        return CreatedAtAction(nameof(GetCreditLineById), new { creditLineResponse.Id }, creditLineResponse);
    }
}
