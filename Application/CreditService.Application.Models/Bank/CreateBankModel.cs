using CreditService.Application.Models.Base;

namespace CreditService.Application.Models.Bank;

public record class CreateBankModel(string Name) : ICreateModel;
