namespace ShopAPI.WebAPI.Pages.Admin;

// Показываем типы атрибутов по-русски, а не кодами из БД
public static class AttributeTypeNames
{
    public static string Display(string? valueType) => valueType switch
    {
        "Text" => "Текст",
        "Decimal" => "Число",
        "Bool" => "Да / Нет",
        _ => valueType ?? string.Empty,
    };
}
