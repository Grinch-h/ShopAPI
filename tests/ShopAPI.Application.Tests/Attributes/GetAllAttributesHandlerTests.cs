using ShopAPI.Application.Attributes.Queries.GetAllAttributes;
using ShopAPI.Application.Tests.Fakes;
using ShopAPI.Domain.Attributes;
using Xunit;

namespace ShopAPI.Application.Tests.Attributes;

public class GetAllAttributesHandlerTests
{
    [Fact]
    public async Task Handle_MapsAllAttributes()
    {
        var repository = new FakeCategoryAttributeRepository();
        repository.Items.Add(CategoryAttribute.Create("Цвет", "Text", null, true));
        repository.Items.Add(CategoryAttribute.Create("Вес", "Decimal", "кг", false));

        var handler = new GetAllAttributesHandler(repository);
        var result = await handler.Handle(new GetAllAttributesQuery(), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, a => a.Name == "Цвет" && a.ValueType == "Text" && a.Unit is null && a.IsActive);
        Assert.Contains(result, a => a.Name == "Вес" && a.ValueType == "Decimal" && a.Unit == "кг" && !a.IsActive);
    }
}
