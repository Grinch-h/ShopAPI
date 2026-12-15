using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Showcase.Filters;

// Проверяет, что фильтры и сортировка относятся к доступным атрибутам категории
// и имеют корректный тип/границы. Используется и витриной, и админским каталогом.
public static class AttributeFilterValidation
{
    public static void EnsureValid(
        IReadOnlyList<AttributeFilter> filters,
        AttributeSort? sort,
        IReadOnlyDictionary<int, CategoryAttribute> availableAttributes)
    {
        foreach (var filter in filters)
        {
            if (!availableAttributes.TryGetValue(filter.AttributeId, out var attribute))
                throw new DomainException(
                    $"Атрибут {filter.AttributeId} не относится к выбранной категории",
                    "Filter.AttributeNotInCategory");

            var expectedKind = attribute.ValueType.Value switch
            {
                "Text" => AttributeFilterKind.Text,
                "Decimal" => AttributeFilterKind.Decimal,
                "Bool" => AttributeFilterKind.Bool,
                _ => throw new DomainException(
                    $"Неподдерживаемый тип атрибута {attribute.ValueType.Value}",
                    "Filter.UnsupportedType"),
            };

            if (filter.Kind != expectedKind)
                throw new DomainException(
                    $"Тип фильтра для атрибута «{attribute.Name.Value}» не совпадает с типом атрибута",
                    "Filter.TypeMismatch");

            ValidateFilterValue(filter, attribute);
        }

        if (sort is not null)
        {
            if (!availableAttributes.TryGetValue(sort.AttributeId, out var sortAttribute))
                throw new DomainException(
                    $"Атрибут сортировки {sort.AttributeId} не относится к выбранной категории",
                    "Filter.AttributeNotInCategory");

            if (sortAttribute.ValueType.Value != "Decimal")
                throw new DomainException(
                    $"Сортировка возможна только по числовому атрибуту, «{sortAttribute.Name.Value}» — не числовой",
                    "Filter.SortNotNumeric");
        }
    }

    private static void ValidateFilterValue(AttributeFilter filter, CategoryAttribute attribute)
    {
        switch (filter.Kind)
        {
            case AttributeFilterKind.Text:
                if (string.IsNullOrWhiteSpace(filter.TextValue))
                    throw new DomainException(
                        $"Для атрибута «{attribute.Name.Value}» не указано строковое значение",
                        "Filter.EmptyValue");
                break;

            case AttributeFilterKind.Decimal:
                if (filter.Min is null && filter.Max is null)
                    throw new DomainException(
                        $"Для атрибута «{attribute.Name.Value}» не указана ни одна граница",
                        "Filter.EmptyRange");

                if (filter.Min is not null && filter.Max is not null && filter.Min > filter.Max)
                    throw new DomainException(
                        $"Минимальное значение для «{attribute.Name.Value}» не может быть больше максимального",
                        "Filter.InvalidRange");
                break;

            case AttributeFilterKind.Bool:
                if (filter.BoolValue is null)
                    throw new DomainException(
                        $"Для атрибута «{attribute.Name.Value}» не указано значение Да/Нет",
                        "Filter.EmptyValue");
                break;
        }
    }
}
