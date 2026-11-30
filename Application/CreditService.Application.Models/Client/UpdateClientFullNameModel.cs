namespace CreditService.Application.Models.Client;

public record class UpdateClientFullNameModel(Guid ClientId, string FullName);
