namespace CreditService.WebHost.Requests.Client;

public record class UpdateClientFullNameRequest(Guid ClientId, string FullName);
