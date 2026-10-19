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

    public string ToKey(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return string.Empty;

        var baseUrl = _options.BaseUrl.TrimEnd('/') + "/";

        if (url.StartsWith(baseUrl, StringComparison.OrdinalIgnoreCase))
            return url.Substring(baseUrl.Length);

        // URL не начинается с базы CDN — возможно, это уже ключ.
        return url;
    }
}
