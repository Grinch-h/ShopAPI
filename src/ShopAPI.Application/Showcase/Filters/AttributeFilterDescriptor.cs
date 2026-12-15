namespace ShopAPI.Application.Showcase.Filters;

// Значение строкового атрибута, доступное для выбора в выпадающем списке фильтра
public record AttributeFilterOption(string Value, int Count);

// Описание атрибута категории, по которому строится UI фильтров
public record AttributeFilterDescriptor(
    int AttributeId,
    string Name,
    string ValueType,
    string? Unit,
    IReadOnlyList<AttributeFilterOption> TextOptions,
    decimal? Min,
    decimal? Max,
    bool HasTrue,
    bool HasFalse);
