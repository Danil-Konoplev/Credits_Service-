using System.Reflection;
using CreditService.Application.Services.Mapping;
using CreditService.Infrastructure.EntityFramework;
using CreditService.WebHost.Helpers;
using CreditService.WebHost.Mapping;
using CreditService.WebHost.Middlewares;
using CreditService.WebHost.Validators.Base;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi;

namespace CreditService.WebHost
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Строка подключения: appsettings.json или переменная окружения
            // ConnectionStrings__ApplicationDbContext (переменная окружения имеет приоритет).
            var dbConnectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));

            if (string.IsNullOrEmpty(dbConnectionString))
            {
                throw new InvalidOperationException("Connection string for ApplicationDbContext is not configured.");
            }

            // Infrastructure: DbContext + репозитории
            builder.Services.AddInfrastructure(dbConnectionString);

            // Application: сервисы use cases
            builder.Services.AddApplicationServices();

            builder.Services.AddAutoMapper(typeof(PresentationProfile), typeof(ApplicationProfile));

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "CreditService API",
                    Description = "API сервиса выдачи кредитов: банки и их кредитные линии, клиенты, " +
                                  "подача заявки на кредит и её рассмотрение банком (одобрить, отклонить, выдать)."
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath);
            });

            // Базовые валидаторы (папка Validators/Base) используются только внутри других через SetValidator,
            // поэтому в DI их не регистрируем: иначе они применялись бы к любым строковым параметрам.
            builder.Services.AddValidatorsFromAssemblyContaining<Program>(
                filter: result => result.ValidatorType.Namespace != typeof(GuidPresentationValidator).Namespace);
            builder.Services.AddFluentValidationAutoValidation();

            builder.Services.AddHealthChecks()
                            .AddCheck<DatabaseHealthCheck>("database");

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseMiddleware<RequestLoggingMiddleware>();
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            app.MapControllers();
            app.MapHealthChecks("/health");

            app.MigrateDatabase<ApplicationDbContext>();

            app.Run();
        }
    }
}
