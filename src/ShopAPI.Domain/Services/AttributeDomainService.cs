using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Policies;

namespace ShopAPI.Domain.Services;

public class AttributeDomainService
{
    private readonly ICategoryAttributeRepository _attributes;
    private readonly AttributePolicy _attributePolicy;

    public AttributeDomainService(
        ICategoryAttributeRepository attributes,
        AttributePolicy attributePolicy)
    {
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
        _attributePolicy = attributePolicy ?? throw new ArgumentNullException(nameof(attributePolicy));
    }

    public async Task<CategoryAttribute> CreateAsync(
        string name,
        string valueTypeCode,
        string? unit,
        CancellationToken ct)
    {
        await _attributePolicy.EnsureNameUniqueAsync(name, ct);

        var attribute = CategoryAttribute.Create(
            name,
            valueTypeCode,
            unit,
            isActive: true);

        await _attributes.AddAsync(attribute, ct);

        return attribute;
    }
}