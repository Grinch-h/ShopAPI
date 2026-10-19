using Microsoft.EntityFrameworkCore;
using Npgsql;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Infrastructure.Persistence;

public static class PostgresExceptionTranslator
{
    public static Exception Translate(Exception exception)
    {
        if (exception is DbUpdateConcurrencyException)
        {
            return new ConflictException(
                "Запись была изменена другим пользователем. Обновите данные и попробуйте снова.",
                "Common.ConcurrencyConflict");
        }

        if (exception is DbUpdateException dbUpdate && dbUpdate.InnerException is PostgresException pg)
        {
            return pg.SqlState switch
            {
                "23505" => TranslateUniqueViolation(pg),
                "23503" => TranslateForeignKeyViolation(pg),
                // 40001 (serialization_failure) намеренно НЕ транслируется:
                // UnitOfWork.ExecuteInSerializableTransactionAsync должен увидеть
                // исходный PostgresException, чтобы сработал retry. Если перевести
                // его здесь, проверка IsSerializationFailure перестанет срабатывать.
                _ => exception
            };
        }

        return exception;
    }

    private static Exception TranslateUniqueViolation(PostgresException pg)
    {
        return pg.ConstraintName switch
        {
            "ux_category_attributes_name" => new ConflictException(
                "Атрибут с таким именем уже существует",
                "Attribute.NameNotUnique"),

            "ux_attribute_values_product_attribute" => new ConflictException(
                "У продукта уже есть значение для этого атрибута",
                "AttributeValue.DuplicateForProduct"),

            _ => new ConflictException(
                $"Нарушение уникальности: {pg.ConstraintName}",
                "Common.UniqueViolation")
        };
    }

    private static Exception TranslateForeignKeyViolation(PostgresException pg)
    {
        return pg.ConstraintName switch
        {
            "fk_categories_parent" => new ScenarioException(
                "Нельзя удалить категорию: у неё есть дочерние категории",
                "Category.HasChildren"),

            "fk_category_attribute_links_attribute" => new ScenarioException(
                "Нельзя удалить атрибут: он используется в категориях",
                "Attribute.UsedInCategories"),

            "fk_attribute_values_attribute" => new ScenarioException(
                "Нельзя удалить атрибут: у товаров есть значения по нему",
                "Attribute.HasProductValues"),

            "fk_products_category" => new ScenarioException(
                "Нельзя удалить категорию: в ней есть товары",
                "Category.HasProducts"),

            _ => new ScenarioException(
                $"Нарушение ссылочной целостности: {pg.ConstraintName}",
                "Common.ForeignKeyViolation")
        };
    }
}