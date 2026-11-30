namespace CreditService.WebHost.Responses.CreditLine;

public record class CreditLineShortResponse(Guid Id, string Name, decimal MinAmount, decimal MaxAmount);
