using Microsoft.Extensions.Options;
using ShopAPI.Application.Abstractions;
using ShopAPI.Infrastructure.Options;

namespace ShopAPI.Infrastructure.Services;

public class CdnImageUrlBuilder : IImageUrlBuilder
{
    private readonly CdnOptions _options;

    public CdnImageUrlBuilder(IOptions<CdnOptions> options)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public string BuildUrl(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return string.Empty;

        var baseUrl = _options.BaseUrl.TrimEnd('/');
        return $"{baseUrl}/{key}";
    }
}