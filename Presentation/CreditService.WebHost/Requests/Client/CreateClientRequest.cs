namespace CreditService.WebHost.Requests.Client;

public record class CreateClientRequest(string FullName, string PassportNumber, DateTime BirthDate);
