using CreditService.Application.Models.Base;

namespace CreditService.Application.Models.Client;

public record class CreateClientModel(string FullName, string PassportNumber, DateTime BirthDate) : ICreateModel;
