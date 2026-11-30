using AutoMapper;
using CreditService.Application.Models.Bank;
using CreditService.Application.Models.Client;
using CreditService.Application.Models.CreditLine;
using CreditService.Application.Models.Loan;
using CreditService.Domain.Entities;
using CreditService.ValueObjects;

namespace CreditService.Application.Services.Mapping;

public class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        // Value Objects -> примитивы
        CreateMap<FullName, string>().ConvertUsing(x => x.Value);
        CreateMap<PassportNumber, string>().ConvertUsing(x => x.Value);
        CreateMap<LoanAmount, decimal>().ConvertUsing(x => x.Value);
        CreateMap<InterestRate, decimal>().ConvertUsing(x => x.Value);
        CreateMap<LoanTermMonths, int>().ConvertUsing(x => x.Value);

        CreateMap<CreditLine, CreditLineModel>()
            .ForCtorParam(nameof(CreditLineModel.BankId), opt => opt.MapFrom(src => src.Bank.Id))
            .ForCtorParam(nameof(CreditLineModel.MinAmount), opt => opt.MapFrom(src => src.MinAmount.Value))
            .ForCtorParam(nameof(CreditLineModel.MaxAmount), opt => opt.MapFrom(src => src.MaxAmount.Value))
            .ForCtorParam(nameof(CreditLineModel.MinInterestRate), opt => opt.MapFrom(src => src.MinInterestRate.Value))
            .ForCtorParam(nameof(CreditLineModel.MaxInterestRate), opt => opt.MapFrom(src => src.MaxInterestRate.Value))
            .ForCtorParam(nameof(CreditLineModel.MinTermMonths), opt => opt.MapFrom(src => src.MinTermMonths.Value))
            .ForCtorParam(nameof(CreditLineModel.MaxTermMonths), opt => opt.MapFrom(src => src.MaxTermMonths.Value));

        CreateMap<Bank, BankModel>()
            .ForMember(dest => dest.CreditLines, opt => opt.MapFrom(src => src.CreditLines));

        CreateMap<Loan, LoanModel>()
            .ForCtorParam(nameof(LoanModel.ClientId), opt => opt.MapFrom(src => src.Client.Id))
            .ForCtorParam(nameof(LoanModel.CreditLineId), opt => opt.MapFrom(src => src.CreditLine.Id))
            .ForCtorParam(nameof(LoanModel.RequestedAmount), opt => opt.MapFrom(src => src.RequestedAmount.Value))
            .ForCtorParam(nameof(LoanModel.RequestedTermMonths), opt => opt.MapFrom(src => src.RequestedTermMonths.Value))
            .ForCtorParam(nameof(LoanModel.ApprovedAmount),
                opt => opt.MapFrom(src => src.ApprovedAmount == null ? (decimal?)null : src.ApprovedAmount.Value))
            .ForCtorParam(nameof(LoanModel.ApprovedRate),
                opt => opt.MapFrom(src => src.ApprovedRate == null ? (decimal?)null : src.ApprovedRate.Value))
            .ForCtorParam(nameof(LoanModel.ApprovedTermMonths),
                opt => opt.MapFrom(src => src.ApprovedTermMonths == null ? (int?)null : src.ApprovedTermMonths.Value))
            .ForCtorParam(nameof(LoanModel.Status), opt => opt.MapFrom(src => src.Status.ToString()))
            // Необязательные Value Objects задаём явно и для свойств, чтобы AutoMapper не пытался
            // сопоставить их повторно по имени (LoanAmount? -> decimal?).
            .ForMember(dest => dest.ApprovedAmount,
                opt => opt.MapFrom(src => src.ApprovedAmount == null ? (decimal?)null : src.ApprovedAmount.Value))
            .ForMember(dest => dest.ApprovedRate,
                opt => opt.MapFrom(src => src.ApprovedRate == null ? (decimal?)null : src.ApprovedRate.Value))
            .ForMember(dest => dest.ApprovedTermMonths,
                opt => opt.MapFrom(src => src.ApprovedTermMonths == null ? (int?)null : src.ApprovedTermMonths.Value))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<Client, ClientModel>()
            .ForCtorParam(nameof(ClientModel.FullName), opt => opt.MapFrom(src => src.FullName.Value))
            .ForCtorParam(nameof(ClientModel.PassportNumber), opt => opt.MapFrom(src => src.PassportNumber.Value))
            .ForMember(dest => dest.Loans, opt => opt.MapFrom(src => src.Loans));
    }
}
