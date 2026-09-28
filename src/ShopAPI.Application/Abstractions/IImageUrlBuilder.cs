namespace ShopAPI.Application.Abstractions;

public interface IImageUrlBuilder
{
    string BuildUrl(string key);
}