using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Domain.Shared.Exceptions;
using Xunit;

namespace ShopAPI.Application.Tests.Showcase;

public class AttributeFilterValidationTests
{
    private static IReadOnlyDictionary<int, ShopAPI.Domain.Attributes.CategoryAttribute> Attributes()
    {
        var repository = new ShowcaseAttributeRepository();
        repository.Add(1, "Цвет", "Text");
        repository.Add(2, "Память", "Decimal", "ГБ");
        repository.Add(3, "Зарядка", "Bool");
        return repository.Items.ToDictionary(a => a.Id);
    }

    [Fact]
    public void ValidFilters_DoNotThrow()
    {
        AttributeFilterValidation.EnsureValid(
            new[]
            {
                new AttributeFilter(1, AttributeFilterKind.Text, "Чёрный", null, null, null),
                new AttributeFilter(2, AttributeFilterKind.Decimal, null, 100m, 500m, null),
                new AttributeFilter(3, AttributeFilterKind.Bool, null, null, null, true),
            },
            new AttributeSort(2, Descending: true),
            Attributes());
    }

    [Fact]
    public void UnknownAttribute_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => AttributeFilterValidation.EnsureValid(
            new[] { new AttributeFilter(99, AttributeFilterKind.Text, "Чёрный", null, null, null) },
            null,
            Attributes()));

        Assert.Equal("Filter.AttributeNotInCategory", ex.ErrorCode);
    }

    [Fact]
    public void TypeMismatch_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => AttributeFilterValidation.EnsureValid(
            new[] { new AttributeFilter(1, AttributeFilterKind.Decimal, null, 1m, null, null) },
            null,
            Attributes()));

        Assert.Equal("Filter.TypeMismatch", ex.ErrorCode);
    }

    [Fact]
    public void DecimalWithoutBounds_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => AttributeFilterValidation.EnsureValid(
            new[] { new AttributeFilter(2, AttributeFilterKind.Decimal, null, null, null, null) },
            null,
            Attributes()));

        Assert.Equal("Filter.EmptyRange", ex.ErrorCode);
    }

    [Fact]
    public void DecimalMinGreaterThanMax_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => AttributeFilterValidation.EnsureValid(
            new[] { new AttributeFilter(2, AttributeFilterKind.Decimal, null, 1000m, 100m, null) },
            null,
            Attributes()));

        Assert.Equal("Filter.InvalidRange", ex.ErrorCode);
    }

    [Fact]
    public void TextWithEmptyValue_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => AttributeFilterValidation.EnsureValid(
            new[] { new AttributeFilter(1, AttributeFilterKind.Text, "  ", null, null, null) },
            null,
            Attributes()));

        Assert.Equal("Filter.EmptyValue", ex.ErrorCode);
    }

    [Fact]
    public void SortByTextAttribute_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => AttributeFilterValidation.EnsureValid(
            Array.Empty<AttributeFilter>(),
            new AttributeSort(1, Descending: false),
            Attributes()));

        Assert.Equal("Filter.SortNotNumeric", ex.ErrorCode);
    }
}
