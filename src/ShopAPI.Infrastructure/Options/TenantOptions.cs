namespace ShopAPI.Infrastructure.Options;

public class TenantOptions
{
    public const string SectionName = "Tenant";

    public int CurrentTenantId { get; set; } = 1;
    public bool IsShowcase { get; set; }
    public bool IsQuantityTracked { get; set; } = true;
}