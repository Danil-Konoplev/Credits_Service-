using AutoMapper;
using CreditService.Application.Models.Client;
using CreditService.Application.Services.Abstractions;
using CreditService.WebHost.Requests.Client;
using CreditService.WebHost.Responses.Client;
using CreditService.WebHost.Responses.Loan;
using Microsoft.AspNetCore.Mvc;

namespace CreditService.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ClientsController(IClientsApplicationService clientsApplicationService,
                               ILoansApplicationService loansApplicationService,
                               IMapper mapper) : ControllerBase
{
    /// <summary>Получить всех клиентов.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ClientShortResponse>))]
    public async Task<IActionResult> GetAllClients(CancellationToken cancellationToken)
    {
        var clients = await clientsApplicationService.GetClientsAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<ClientShortResponse>>(clients));
    }

    /// <summary>Получить клиента по id (вместе с его кредитами).</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ClientDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetClientById(Guid id, CancellationToken cancellationToken)
    {
        var client = await clientsApplicationService.GetClientByIdAsync(id, cancellationToken);
        if (client is null)
            return NotFound($"Client with id:{id} not found");
        return Ok(mapper.Map<ClientDetailedResponse>(client));
    }

    /// <summary>Найти клиента по номеру паспорта (формат "XXXX XXXXXX").</summary>
    [HttpGet("by-passport/{passportNumber}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ClientDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetClientByPassportNumber(string passportNumber, CancellationToken cancellationToken)
    {
        var client = await clientsApplicationService.GetClientByPassportNumberAsync(passportNumber, cancellationToken);
        if (client is null)
            return NotFound($"Client with passport number:{passportNumber} not found");
        return Ok(mapper.Map<ClientDetailedResponse>(client));
    }

    /// <summary>Получить все кредиты клиента.</summary>
    [HttpGet("{id:guid}/loans")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<LoanDetailedResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetClientLoans(Guid id, CancellationToken cancellationToken)
    {
        if (await clientsApplicationService.GetClientByIdAsync(id, cancellationToken) is null)
            return NotFound($"Client with id:{id} not found");

        var loans = await loansApplicationService.GetLoansByClientIdAsync(id, cancellationToken);
        return Ok(mapper.Map<IEnumerable<LoanDetailedResponse>>(loans));
    }

    /// <summary>Зарегистрировать клиента.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ClientShortResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(string))]
    public async Task<IActionResult> CreateClient(CreateClientRequest request, CancellationToken cancellationToken)
    {
        if (await clientsApplicationService.GetClientByPassportNumberAsync(request.PassportNumber, cancellationToken) is not null)
            return Conflict($"Client with passport number:{request.PassportNumber} already exists");

        var client = mapper.Map<CreateClientModel>(request);
        var createdClient = await clientsApplicationService.CreateClientAsync(client, cancellationToken);
        if (createdClient is null)
            return BadRequest("Client can not be created");

        var clientResponse = mapper.Map<ClientShortResponse>(createdClient);
        return CreatedAtAction(nameof(GetClientById), new { clientResponse.Id }, clientResponse);
    }

    /// <summary>Изменить ФИО клиента.</summary>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ClientShortResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> UpdateClientFullName(UpdateClientFullNameRequest request, CancellationToken cancellationToken)
    {
        var client = await clientsApplicationService.UpdateFullNameAsync(
            mapper.Map<UpdateClientFullNameModel>(request), cancellationToken);
        if (client is null)
            return NotFound($"Client with id:{request.ClientId} not found");
        return Ok(mapper.Map<ClientShortResponse>(client));
    }

    /// <summary>Удалить клиента (нельзя, если у него есть кредиты).</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(string))]
    public async Task<IActionResult> DeleteClient(Guid id, CancellationToken cancellationToken)
    {
        var client = await clientsApplicationService.GetClientByIdAsync(id, cancellationToken);
        if (client is null)
            return NotFound($"Client with id:{id} not found");

        if (client.Loans.Any())
            return Conflict($"Client with id:{id} has loans and can not be deleted");

        await clientsApplicationService.DeleteClientAsync(id, cancellationToken);
        return NoContent();
    }
}
