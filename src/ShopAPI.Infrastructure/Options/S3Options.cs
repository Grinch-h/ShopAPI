namespace ShopAPI.Infrastructure.Options;

public class S3Options
{
    public const string SectionName = "S3";

    public string Endpoint { get; set; } = string.Empty;
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string Bucket { get; set; } = string.Empty;
    public string Region { get; set; } = "us-east-1";
    public bool UseSsl { get; set; }
}