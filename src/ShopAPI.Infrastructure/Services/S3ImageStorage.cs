using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Infrastructure.Options;

namespace ShopAPI.Infrastructure.Services;

public class S3ImageStorage : IImageStorage
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png"
    };

    private readonly S3Options _options;
    private readonly IAmazonS3 _client;

    public S3ImageStorage(IOptions<S3Options> options)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));

        var config = new AmazonS3Config
        {
            ServiceURL = EnsureScheme(_options.Endpoint, _options.UseSsl),
            ForcePathStyle = true,
            AuthenticationRegion = _options.Region,
        };

        var credentials = new BasicAWSCredentials(_options.AccessKey, _options.SecretKey);
        _client = new AmazonS3Client(credentials, config);
    }

    public async Task<string> UploadAsync(
        Stream stream,
        string contentType,
        string originalFileName,
        CancellationToken ct)
    {
        if (stream is null) throw new ArgumentNullException(nameof(stream));

        var extension = ResolveExtension(originalFileName, contentType);
        var now = DateTime.UtcNow;

        var key = $"{now:yyyy}/{now:MM}/{now:dd}/{Guid.NewGuid()}{extension}";

        var request = new PutObjectRequest
        {
            BucketName = _options.Bucket,
            Key = key,
            InputStream = stream,
            ContentType = contentType,
            AutoCloseStream = false,
        };

        await _client.PutObjectAsync(request, ct);

        return key;
    }

    public async Task DeleteAsync(string key, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Ключ не может быть пустым", nameof(key));

        var request = new DeleteObjectRequest
        {
            BucketName = _options.Bucket,
            Key = key,
        };

        await _client.DeleteObjectAsync(request, ct);
    }

    private static string EnsureScheme(string endpoint, bool useSsl)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
            throw new ArgumentException("S3 endpoint не может быть пустым", nameof(endpoint));

        if (endpoint.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            endpoint.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return endpoint;
        }

        var scheme = useSsl ? "https://" : "http://";
        return scheme + endpoint;
    }

    private static string ResolveExtension(string originalFileName, string contentType)
    {
        var ext = Path.GetExtension(originalFileName);

        if (!string.IsNullOrWhiteSpace(ext) && AllowedExtensions.Contains(ext))
            return ext.ToLowerInvariant();

        return contentType?.ToLowerInvariant() switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            _ => throw new DomainException(
                $"Неподдерживаемый формат изображения: {contentType}",
                "Image.UnsupportedFormat")
        };
    }
}