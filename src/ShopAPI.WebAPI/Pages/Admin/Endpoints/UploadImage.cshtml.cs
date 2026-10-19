using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.WebAPI.Pages.Admin.Endpoints;

public class UploadImageModel : PageModel
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png"
    };

    private readonly IImageStorage _imageStorage;
    private readonly IImageUrlBuilder _imageUrlBuilder;
    private readonly ILogger<UploadImageModel> _logger;

    public UploadImageModel(
        IImageStorage imageStorage,
        IImageUrlBuilder imageUrlBuilder,
        ILogger<UploadImageModel> logger)
    {
        _imageStorage = imageStorage ?? throw new ArgumentNullException(nameof(imageStorage));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    // Страница нужна только как обработчик POST; GET не имеет смысла.
    public IActionResult OnGet() => new StatusCodeResult(StatusCodes.Status405MethodNotAllowed);

    public async Task<IActionResult> OnPostAsync(IFormFile? file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            // Тело могло быть отброшено раньше — на лимите Kestrel (11 МБ):
            // тогда до обработчика форма доходит без файла.
            if (Request.ContentLength > MaxFileSizeBytes)
                return JsonError(StatusCodes.Status413PayloadTooLarge, "Файл слишком большой");

            return JsonError(StatusCodes.Status400BadRequest, "Файл не выбран");
        }

        if (file.Length > MaxFileSizeBytes)
            return JsonError(StatusCodes.Status400BadRequest, "Файл больше 10 МБ");

        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            return JsonError(StatusCodes.Status400BadRequest, "Поддерживаются только JPG и PNG");

        var contentType = ResolveContentType(file.ContentType, extension);

        try
        {
            using var stream = file.OpenReadStream();

            var key = await _imageStorage.UploadAsync(stream, contentType, file.FileName, ct);
            var url = _imageUrlBuilder.BuildUrl(key);

            return new JsonResult(new { key, url });
        }
        catch (DomainException ex)
        {
            return JsonError(StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось загрузить изображение {FileName}", file.FileName);

            return JsonError(
                StatusCodes.Status500InternalServerError,
                "Не удалось загрузить изображение. Попробуйте позже.");
        }
    }

    private static IActionResult JsonError(int statusCode, string message)
        => new JsonResult(new { error = message }) { StatusCode = statusCode };

    private static string ResolveContentType(string? contentType, string extension)
    {
        if (!string.IsNullOrWhiteSpace(contentType) &&
            contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return contentType;
        }

        return extension.Equals(".png", StringComparison.OrdinalIgnoreCase)
            ? "image/png"
            : "image/jpeg";
    }
}
