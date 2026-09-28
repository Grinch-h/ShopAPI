namespace ShopAPI.Infrastructure.Options;

public class CdnOptions
{
    public const string SectionName = "Cdn";

    public string BaseUrl { get; set; } = string.Empty;
}