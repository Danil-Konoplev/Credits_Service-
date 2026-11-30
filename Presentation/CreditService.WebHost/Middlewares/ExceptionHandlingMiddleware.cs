using CreditService.Domain.Entities;
using CreditService.Domain.Exceptions;
using CreditService.WebHost.Responses;
using Microsoft.EntityFrameworkCore;

namespace CreditService.WebHost.Middlewares;

/// <summary>
/// Перехватывает исключения из Domain/Application/Infrastructure и превращает их в понятный HTTP-ответ,
/// чтобы клиент получал 400/409 с текстом ошибки, а не 500 со стектрейсом.
/// </summary>
public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (status, error) = exception switch
        {
            // нарушение бизнес-правил: недопустимый переход статуса заявки, чужая заявка
            InvalidLoanStatusTransitionException => (StatusCodes.Status409Conflict, "InvalidLoanStatusTransition"),
            LoanNotBelongClientException => (StatusCodes.Status409Conflict, "LoanNotBelongClient"),
            // удаление записи, на которую ссылаются другие (например, банк с выданными кредитами)
            DbUpdateException => (StatusCodes.Status409Conflict, "RelatedDataExists"),
            // некорректные данные: день платежа, дата рождения, значения Value Objects
            InvalidPaymentDayException => (StatusCodes.Status400BadRequest, "InvalidPaymentDay"),
            InvalidBirthDateException => (StatusCodes.Status400BadRequest, "InvalidBirthDate"),
            ArgumentException => (StatusCodes.Status400BadRequest, "InvalidArgument"),
            OperationCanceledException => (499, "RequestCancelled"),
            _ => (StatusCodes.Status500InternalServerError, "InternalServerError")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Необработанное исключение при запросе {Method} {Path}",
                context.Request.Method, context.Request.Path);
        else
            logger.LogWarning("Запрос {Method} {Path} завершился ошибкой {Status}: {Message}",
                context.Request.Method, context.Request.Path, status, exception.Message);

        var message = status switch
        {
            StatusCodes.Status500InternalServerError => "Внутренняя ошибка сервера",
            StatusCodes.Status409Conflict when exception is DbUpdateException =>
                "Операция невозможна: на запись ссылаются другие данные (например, кредиты)",
            _ => exception.Message
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new ErrorResponse(status, error, message, context.TraceIdentifier));
    }
}
