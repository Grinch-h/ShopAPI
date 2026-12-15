using Microsoft.Extensions.Logging.Abstractions;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.WebAPI.Pages.Admin;
using Xunit;

namespace ShopAPI.WebAPI.Tests;

public class AttributeTypeNamesTests
{
    [Theory]
    [InlineData("Text", "Текст")]
    [InlineData("Decimal", "Число")]
    [InlineData("Bool", "Да / Нет")]
    [InlineData("Custom", "Custom")]
    [InlineData(null, "")]
    public void Display_MapsCodesToRussianLabels(string? code, string expected)
    {
        Assert.Equal(expected, AttributeTypeNames.Display(code));
    }
}

public class AdminPageModelTests
{
    private sealed class TestPageModel : AdminPageModel
    {
        public TestPageModel() : base(NullLogger.Instance) { }

        public string KeyFor(Exception exception) => GetErrorKey(exception);
    }

    [Fact]
    public void GetErrorKey_ConflictException_MapsToRowVersionField()
    {
        var model = new TestPageModel();

        Assert.Equal("Input.RowVersion", model.KeyFor(new ConflictException("conflict")));
    }

    [Fact]
    public void GetErrorKey_OtherExceptions_UseGeneralSummary()
    {
        var model = new TestPageModel();

        Assert.Equal(string.Empty, model.KeyFor(new DomainException("domain")));
        Assert.Equal(string.Empty, model.KeyFor(new InvalidOperationException("other")));
    }
}
