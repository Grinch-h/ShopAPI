using ShopAPI.Application.Products.Dtos;
using ShopAPI.Application.Products.Commands.CreateProductCommand;
using Xunit;

namespace ShopAPI.Application.Tests.Products;

public class CreateProductIsActiveTests
{
    [Fact]
    public void Validator_AllowsInactiveProduct()
    {
        var command = new CreateProductCommand(
            "Товар",
            1,
            new MoneyInputDto(100m, "RUB"),
            1,
            null,
            null,
            null,
            false,
            null);

        var result = new CreateProductValidator().Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Command_PreservesInactiveFlag()
    {
        var command = new CreateProductCommand(
            "Товар",
            1,
            new MoneyInputDto(100m, "RUB"),
            1,
            null,
            null,
            null,
            false,
            null);

        Assert.False(command.IsActive);
    }
}
