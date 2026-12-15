namespace ShopAPI.Application.Showcase.Filters;

// Сортировка по числовому атрибуту; Descending = true — по убыванию
public record AttributeSort(int AttributeId, bool Descending);
