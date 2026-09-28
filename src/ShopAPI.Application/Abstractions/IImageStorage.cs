namespace ShopAPI.Application.Abstractions;

public interface IImageStorage
{
    Task<string> UploadAsync(
        Stream stream,
        string contentType,
        string originalFileName,
        CancellationToken ct);

    Task DeleteAsync(string key, CancellationToken ct);
}