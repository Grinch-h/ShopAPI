using ShopAPI.Application.Attributes.Commands.CreateCategoryAttribute;
using ShopAPI.Application.Categories.Commands.CreateCategory;
using Xunit;

namespace ShopAPI.Application.Tests.Validators;

public class CreateCategoryValidatorsTests
{
    [Fact]
    public void CreateCategory_ValidCommand_HasNoErrors()
    {
        var command = new CreateCategoryCommand("Электроника", "img.png", true, null, new[] { 1, 2 });

        var result = new CreateCategoryValidator().Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateCategory_DuplicateAttributeIds_Fail()
    {
        var command = new CreateCategoryCommand("Электроника", null, true, null, new[] { 1, 1 });

        var result = new CreateCategoryValidator().Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("дубликаты"));
    }

    [Fact]
    public void CreateCategoryAttribute_TextWithUnit_Fails()
    {
        var command = new CreateCategoryAttributeCommand("Цвет", "Text", "кг");

        var result = new CreateCategoryAttributeValidator().Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("только для атрибутов типа Decimal"));
    }

    [Fact]
    public void CreateCategoryAttribute_DecimalWithUnit_IsValid()
    {
        var command = new CreateCategoryAttributeCommand("Вес", "Decimal", "кг");

        var result = new CreateCategoryAttributeValidator().Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateCategoryAttribute_InvalidType_Fails()
    {
        var command = new CreateCategoryAttributeCommand("Цвет", "Number", null);

        var result = new CreateCategoryAttributeValidator().Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Text, Decimal, Bool"));
    }
}
