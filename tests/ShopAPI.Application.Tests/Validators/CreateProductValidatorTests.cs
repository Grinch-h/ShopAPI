using ShopAPI.Application.Products.Commands.CreateProductCommand;
using ShopAPI.Application.Products.Dtos;
using Xunit;

namespace ShopAPI.Application.Tests.Validators;

public class CreateProductValidatorTests
{
    private static CreateProductCommand ValidCommand() => new(
        "iPhone",
        1,
        new MoneyInputDto(100m, "RUB"),
        5,
        "main.png",
        new[] { "add.png" },
        "Описание",
        true,
        new[] { new AttributeValueInputDto(1, "Text", "Чёрный", null, null) });

    [Fact]
    public void ValidCommand_HasNoErrors()
    {
        var result = new CreateProductValidator().Validate(ValidCommand());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyName_AndNonPositiveCategory_Fail()
    {
        var command = ValidCommand() with { Name = "", CategoryId = 0 };

        var result = new CreateProductValidator().Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Name");
        Assert.Contains(result.Errors, e => e.PropertyName == "CategoryId");
    }

    [Fact]
    public void NegativeQuantity_Fails()
    {
        var command = ValidCommand() with { Quantity = -1 };

        var result = new CreateProductValidator().Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Quantity");
    }

    [Fact]
    public void InconsistentAttributeValue_Fails()
    {
        var command = ValidCommand() with
        {
            AttributeValues = new[] { new AttributeValueInputDto(1, "Text", null, 5m, null) },
        };

        var result = new CreateProductValidator().Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Значение должно соответствовать типу"));
    }

    [Fact]
    public void TooManyAdditionalImages_Fails()
    {
        var images = Enumerable.Range(0, 11).Select(i => $"{i}.png").ToList();
        var command = ValidCommand() with { AdditionalImageKeys = images };

        var result = new CreateProductValidator().Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("больше 10"));
    }
}
