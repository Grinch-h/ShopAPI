using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAttributeFilterIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE INDEX IF NOT EXISTS ix_attribute_values_attribute_id_value_decimal
                    ON attribute_values (attribute_id, value_decimal)
                    WHERE value_decimal IS NOT NULL;
                CREATE INDEX IF NOT EXISTS ix_attribute_values_attribute_id_value_text
                    ON attribute_values (attribute_id, value_text)
                    WHERE value_text IS NOT NULL;
                CREATE INDEX IF NOT EXISTS ix_attribute_values_attribute_id_value_bool
                    ON attribute_values (attribute_id, value_bool)
                    WHERE value_bool IS NOT NULL;
                CREATE INDEX IF NOT EXISTS ix_products_category_id_is_active
                    ON products (category_id, is_active);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS ix_attribute_values_attribute_id_value_decimal;
                DROP INDEX IF EXISTS ix_attribute_values_attribute_id_value_text;
                DROP INDEX IF EXISTS ix_attribute_values_attribute_id_value_bool;
                DROP INDEX IF EXISTS ix_products_category_id_is_active;
                """);
        }
    }
}
