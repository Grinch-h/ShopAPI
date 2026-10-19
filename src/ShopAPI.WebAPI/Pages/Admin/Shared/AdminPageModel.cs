using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.WebAPI.Pages.Admin;

public abstract class AdminPageModel : PageModel
{
    protected AdminPageModel(ILogger logger)
    {
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected ILogger Logger { get; }

    /// <summary>
    /// Ключ ModelState для сообщения об ошибке. По умолчанию — пустой, тогда сообщение
    /// попадает в общий блок (asp-validation-summary). Страница может переопределить метод,
    /// чтобы показать ошибку под конкретным полем.
    /// </summary>
    protected virtual string GetErrorKey(Exception exception) => exception switch
    {
        // Конфликт конкурентности — привязываем к скрытому полю RowVersion,
        // чтобы сообщение гарантированно попало в блок ошибок формы.
        ConflictException => "Input.RowVersion",
        _ => string.Empty,
    };

    protected async Task<IActionResult> ExecuteAsync(Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (ValidationException ex)
        {
            AddValidationErrors(ex);
            return Page();
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(GetErrorKey(ex), ex.Message);
            return Page();
        }
        catch (ScenarioException ex)
        {
            ModelState.AddModelError(GetErrorKey(ex), ex.Message);
            return Page();
        }
        catch (ConflictException ex)
        {
            // Для страницы это не «падение», а повторный показ формы с сообщением,
            // но статус отдаём корректный — 409, как и в API-ветке middleware.
            HttpContext.Response.StatusCode = StatusCodes.Status409Conflict;
            ModelState.AddModelError(GetErrorKey(ex), ex.Message);
            return Page();
        }
        catch (TechnicalException ex)
        {
            // Причина 500 должна остаться в логах, пользователю — только общее сообщение.
            Logger.LogError(ex,
                "Техническая ошибка на странице {Path}",
                HttpContext.Request.Path.Value);

            ModelState.AddModelError(GetErrorKey(ex), "Произошла техническая ошибка. Попробуйте позже.");
            return Page();
        }
    }

    private void AddValidationErrors(ValidationException exception)
    {
        foreach (var error in exception.Errors)
        {
            // FluentValidation возвращает имя свойства без префикса ("Name"),
            // а поля формы привязаны к модели Input ("Input.Name").
            // Без префикса asp-validation-for не находит ошибку и не показывает её под полем.
            var key = string.IsNullOrEmpty(error.PropertyName)
                ? string.Empty
                : $"Input.{error.PropertyName}";

            ModelState.AddModelError(key, error.ErrorMessage);
        }
    }
}
