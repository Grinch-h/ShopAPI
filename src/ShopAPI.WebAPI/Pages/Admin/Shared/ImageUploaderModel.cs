namespace ShopAPI.WebAPI.Pages.Admin;

// Параметры партиала _ImageUploader
public class ImageUploaderModel
{
    // Имя поля формы, куда попадёт ключ изображения (например, Input.ImageKey)
    public string FieldName { get; set; } = "ImageKey";

    // Текущий ключ изображения при редактировании
    public string? CurrentKey { get; set; }

    // Готовый URL текущего изображения — показываем его в превью
    public string? CurrentUrl { get; set; }

    // Подпись поля
    public string Label { get; set; } = "Изображение";
}
