namespace ShopAPI.Application.Showcase.Filters;

public enum AttributeFilterKind
{
    Text,
    Decimal,
    Bool,
}

// Условие фильтрации по одному атрибуту товара.
// Decimal принимает любую комбинацию Min/Max (одну или обе границы),
// Text — точное значение, Bool — да/нет.
public record AttributeFilter(
    int AttributeId,
    AttributeFilterKind Kind,
    string? TextValue,
    decimal? Min,
    decimal? Max,
    bool? BoolValue);
