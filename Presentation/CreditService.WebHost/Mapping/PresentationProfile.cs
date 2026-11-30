using AutoMapper;
using CreditService.Application.Models.Bank;
using CreditService.Application.Models.Client;
using CreditService.Application.Models.CreditLine;
using CreditService.Application.Models.Loan;
using CreditService.WebHost.Requests.Bank;
using CreditService.WebHost.Requests.Client;
using CreditService.WebHost.Requests.CreditLine;
using CreditService.WebHost.Requests.Loan;
using CreditService.WebHost.Responses.Bank;
using CreditService.WebHost.Responses.Client;
using CreditService.WebHost.Responses.CreditLine;
using CreditService.WebHost.Responses.Loan;

namespace CreditService.WebHost.Mapping;

public class PresentationProfile : Profile
{
    public PresentationProfile()
    {
        CreateMap<BankModel, BankShortResponse>();
        CreateMap<BankModel, BankDetailedResponse>();
        CreateMap<CreateBankRequest, CreateBankModel>();

        CreateMap<CreditLineModel, CreditLineShortResponse>();
        CreateMap<CreditLineModel, CreditLineDetailedResponse>();
        CreateMap<CreateCreditLineRequest, CreateCreditLineModel>();

        CreateMap<ClientModel, ClientShortResponse>();
        CreateMap<ClientModel, ClientDetailedResponse>();
        CreateMap<CreateClientRequest, CreateClientModel>();
        CreateMap<UpdateClientFullNameRequest, UpdateClientFullNameModel>();

        CreateMap<LoanModel, LoanShortResponse>();
        CreateMap<LoanModel, LoanDetailedResponse>();
        CreateMap<ApplyForLoanRequest, ApplyForLoanModel>();
        CreateMap<ApproveLoanRequest, ApproveLoanModel>();
    }
}
