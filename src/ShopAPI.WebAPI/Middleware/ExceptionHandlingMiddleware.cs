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
        // Такие ошибки возникают до биндинга модели (например, превышен лимит тела запроса).
        // Отдаём JSON, иначе fetch на /Admin/UploadImage получит HTML-редирект на /error.
        if (exception is BadHttpRequestException badRequest)
        {
            var statusCode = badRequest.StatusCode == 0
                ? StatusCodes.Status400BadRequest
                : badRequest.StatusCode;

            _logger.LogWarning(badRequest,
                "Некорректный запрос {Path} со статусом {StatusCode}",
                context.Request.Path, statusCode);

            await WriteJsonErrorAsync(
                context,
                statusCode,
                "Common.BadRequest",
                statusCode == StatusCodes.Status413PayloadTooLarge
                    ? "Файл слишком большой"
                    : "Некорректный запрос");

            return;
        }

        var isApi = context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase);

        if (isApi)
            await HandleApiExceptionAsync(context, exception);
        else
            HandleWebException(context, exception);
    }

    private static async Task WriteJsonErrorAsync(
        HttpContext context,
        int statusCode,
        string errorCode,
        string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new ErrorResponse
        {
            Error = errorCode,
            Message = message,
        });
    }

    // ===== API JSON-ответ =====

    private async Task HandleApiExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorCode, message, errors) = MapException(exception);

        LogException(exception, statusCode, errorCode, context.Request.Path);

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

    // =====Razor Pages редирект на error =====

    private void HandleWebException(HttpContext context, Exception exception)
    {
        _logger.LogError(exception,
            "Unhandled exception on page {Path}: {Message}",
            context.Request.Path, exception.Message);

        // Если ответ уже начал отдаваться, Redirect выбросит InvalidOperationException
        // и замаскирует исходную ошибку. В этом случае редирект невозможен.
        if (context.Response.HasStarted)
        {
            _logger.LogWarning(
                "Response has already started for {Path}, redirect to /error is skipped",
                context.Request.Path);

            return;
        }

        context.Response.Redirect("/error");
    }

    // ===== Маппинг исключений =====

    private (int StatusCode, string ErrorCode, string Message, List<ValidationError>? Errors) MapException(
        Exception exception)
    {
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

        if (exception is DomainException domain)
        {
            return (StatusCodes.Status400BadRequest,
                domain.ErrorCode ?? "Domain.Error",
                domain.Message,
                null);
        }

        if (exception is ScenarioException scenario)
        {
            var code = scenario.ErrorCode ?? "Scenario.Error";
            var status = code.EndsWith(".NotFound", StringComparison.OrdinalIgnoreCase)
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status400BadRequest;

            return (status, code, scenario.Message, null);
        }

        if (exception is ConflictException conflict)
        {
            return (StatusCodes.Status409Conflict,
                conflict.ErrorCode ?? "Common.Conflict",
                conflict.Message,
                null);
        }

        if (exception is TechnicalException technical)
        {
            return (StatusCodes.Status500InternalServerError,
                technical.ErrorCode ?? "Common.Technical",
                "Внутренняя ошибка. Попробуйте позже.",
                null);
        }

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

        return (StatusCodes.Status500InternalServerError,
            "Common.InternalError",
            "Внутренняя ошибка сервера.",
            null);
    }

    private void LogException(Exception exception, int statusCode, string errorCode, PathString path)
    {
        if (statusCode >= 500)
        {
            _logger.LogError(exception,
                "API error {ErrorCode} with status {StatusCode} at {Path}: {Message}",
                errorCode, statusCode, path, exception.Message);
        }
        else
        {
            _logger.LogInformation(
                "API error {ErrorCode} with status {StatusCode} at {Path}: {Message}",
                errorCode, statusCode, path, exception.Message);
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