namespace ShopAPI.Application.Abstractions;

public interface IImageUrlBuilder
{
    /// <summary>Собирает публичный URL из ключа изображения.</summary>
    string BuildUrl(string key);

    /// <summary>Извлекает ключ из публичного URL (обратная операция к <see cref="BuildUrl"/>).</summary>
    string ToKey(string url);
}
