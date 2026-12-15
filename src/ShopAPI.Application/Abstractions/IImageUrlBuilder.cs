namespace ShopAPI.Application.Abstractions;

public interface IImageUrlBuilder
{
    // Собирает публичный URL из ключа изображения
    string BuildUrl(string key);

    // Достаёт ключ из публичного URL — обратная операция к BuildUrl
    string ToKey(string url);
}
