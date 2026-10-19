namespace ShopAPI.WebAPI.Pages.Admin;

/// <summary>
/// Параметры партиала <c>_ImageUploader</c>.
/// </summary>
public class ImageUploaderModel
{
    /// <summary>Имя поля формы, в которое попадает ключ изображения (например, <c>Input.ImageKey</c>).</summary>
    public string FieldName { get; set; } = "ImageKey";

    /// <summary>Текущий ключ изображения (при редактировании).</summary>
    public string? CurrentKey { get; set; }

    /// <summary>Готовый URL текущего изображения для превью.</summary>
    public string? CurrentUrl { get; set; }

    /// <summary>Подпись поля.</summary>
    public string Label { get; set; } = "Изображение";
}
