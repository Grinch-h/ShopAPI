using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Infrastructure.Persistence;

namespace ShopAPI.WebAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorCode, message, errors) = MapException(exception);

        LogException(exception, statusCode, errorCode);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse
        {
            Error = errorCode,
            Message = message,
            Errors = errors,
        };

        await context.Response.WriteAsJsonAsync(response);
    }

    private (int StatusCode, string ErrorCode, string Message, List<ValidationError>? Errors) MapException(
        Exception exception)
    {
        // FluentValidation
        if (exception is ValidationException validation)
        {
            var errors = validation.Errors
                .Select(e => new ValidationError
                {
                    Field = e.PropertyName,
                    Message = e.ErrorMessage,
                })
                .ToList();

            return (StatusCodes.Status400BadRequest, "Validation.Failed", "Ошибка валидации", errors);
        }

        // DomainException — нарушено бизнес-правило
        if (exception is DomainException domain)
        {
            return (StatusCodes.Status400BadRequest,
                domain.ErrorCode ?? "Domain.Error",
                domain.Message,
                null);
        }

        // ScenarioException — ошибка сценария
        if (exception is ScenarioException scenario)
        {
            var code = scenario.ErrorCode ?? "Scenario.Error";
            var status = code.EndsWith(".NotFound", StringComparison.OrdinalIgnoreCase)
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status400BadRequest;

            return (status, code, scenario.Message, null);
        }

        // ConflictException — конфликт данных
        if (exception is ConflictException conflict)
        {
            return (StatusCodes.Status409Conflict,
                conflict.ErrorCode ?? "Common.Conflict",
                conflict.Message,
                null);
        }

        // TechnicalException — техническая ошибка
        if (exception is TechnicalException technical)
        {
            return (StatusCodes.Status500InternalServerError,
                technical.ErrorCode ?? "Common.Technical",
                "Внутренняя ошибка. Попробуйте позже.",
                null);
        }

        // DbUpdateException — сырое исключение от EF Core, которое не поймал UnitOfWork
        // (например, при обычном SaveChangesAsync без обёртки в Serializable)
        if (exception is DbUpdateException dbUpdate)
        {
            var translated = PostgresExceptionTranslator.Translate(dbUpdate);
            if (!ReferenceEquals(translated, dbUpdate))
                return MapException(translated);

            return (StatusCodes.Status500InternalServerError,
                "Common.DatabaseError",
                "Ошибка базы данных. Попробуйте позже.",
                null);
        }

        // Всё остальное — 500
        return (StatusCodes.Status500InternalServerError,
            "Common.InternalError",
            "Внутренняя ошибка сервера.",
            null);
    }

    private void LogException(Exception exception, int statusCode, string errorCode)
    {
        if (statusCode >= 500)
        {
            _logger.LogError(exception,
                "Ошибка {ErrorCode} со статусом {StatusCode}: {Message}",
                errorCode, statusCode, exception.Message);
        }
        else
        {
            _logger.LogInformation(
                "Ошибка {ErrorCode} со статусом {StatusCode}: {Message}",
                errorCode, statusCode, exception.Message);
        }
    }

    private class ErrorResponse
    {
        public string Error { get; set; } = null!;
        public string Message { get; set; } = null!;
        public List<ValidationError>? Errors { get; set; }
    }

    private class ValidationError
    {
        public string Field { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}