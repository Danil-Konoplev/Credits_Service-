using CreditService.Application.Services;
using CreditService.Application.Services.Abstractions;
using CreditService.Domain.Repositories.Abstractions;
using CreditService.Infrastructure.EntityFramework;
using CreditService.Infrastructure.Repositories.Implementations.EF;

namespace CreditService.WebHost.Helpers;

/// <summary>DI-регистрация слоёв. Вынесено из Program.cs, чтобы он не разрастался.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string dbConnectionString)
    {
        services.AddNpgsql<ApplicationDbContext>(dbConnectionString, options =>
        {
            options.MigrationsAssembly("CreditService.Infrastructure.EntityFramework");
        });

        services.AddScoped<IBankRepository, EfBankRepository>();
        services.AddScoped<ICreditLineRepository, EfCreditLineRepository>();
        services.AddScoped<IClientRepository, EfClientRepository>();
        services.AddScoped<ILoanRepository, EfLoanRepository>();

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IBanksApplicationService, BanksApplicationService>();
        services.AddScoped<ICreditLinesApplicationService, CreditLinesApplicationService>();
        services.AddScoped<IClientsApplicationService, ClientsApplicationService>();
        services.AddScoped<ILoansApplicationService, LoansApplicationService>();
        services.AddScoped<ILendingApplicationService, LendingApplicationService>();

        return services;
    }
}
