using AutoMapper;
using CreditService.Application.Models.Bank;
using CreditService.Application.Services.Abstractions;
using CreditService.WebHost.Requests.Bank;
using CreditService.WebHost.Responses.Bank;
using CreditService.WebHost.Responses.CreditLine;
using Microsoft.AspNetCore.Mvc;

namespace CreditService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class BanksController(IBanksApplicationService banksApplicationService,
                             ICreditLinesApplicationService creditLinesApplicationService,
                             IMapper mapper) : ControllerBase
{
    /// <summary>Получить все банки.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<BankShortResponse>))]
    public async Task<IActionResult> GetAllBanks(CancellationToken cancellationToken)
    {
        var banks = await banksApplicationService.GetBanksAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<BankShortResponse>>(banks));
    }

    /// <summary>Получить банк по id (вместе с его кредитными линиями).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BankDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetBankById(Guid id, CancellationToken cancellationToken)
    {
        var bank = await banksApplicationService.GetBankByIdAsync(id, cancellationToken);
        if (bank is null)
            return NotFound($"Bank with id:{id} not found");
        return Ok(mapper.Map<BankDetailedResponse>(bank));
    }

    /// <summary>Получить кредитные линии банка.</summary>
    [HttpGet("{id:guid}/credit-lines")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CreditLineDetailedResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetBankCreditLines(Guid id, CancellationToken cancellationToken)
    {
        if (await banksApplicationService.GetBankByIdAsync(id, cancellationToken) is null)
            return NotFound($"Bank with id:{id} not found");

        var creditLines = await creditLinesApplicationService.GetCreditLinesByBankIdAsync(id, cancellationToken);
        return Ok(mapper.Map<IEnumerable<CreditLineDetailedResponse>>(creditLines));
    }

    /// <summary>Добавить банк.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(BankShortResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(string))]
    public async Task<IActionResult> CreateBank(CreateBankRequest request, CancellationToken cancellationToken)
    {
        if (await banksApplicationService.IsNameTakenAsync(request.Name, cancellationToken))
            return Conflict($"Bank with name:{request.Name} already exists");

        var bank = mapper.Map<CreateBankModel>(request);
        var createdBank = await banksApplicationService.CreateBankAsync(bank, cancellationToken);
        if (createdBank is null)
            return BadRequest("Bank can not be created");

        var bankResponse = mapper.Map<BankShortResponse>(createdBank);
        return CreatedAtAction(nameof(GetBankById), new { bankResponse.Id }, bankResponse);
    }

    /// <summary>Удалить банк (вместе с кредитными линиями; нельзя, если по ним есть кредиты).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(string))]
    public async Task<IActionResult> DeleteBank(Guid id, CancellationToken cancellationToken)
    {
        if (!await banksApplicationService.DeleteBankAsync(id, cancellationToken))
            return NotFound($"Bank with id:{id} not found");
        return NoContent();
    }
}
