using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameAutoIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_product_images_product_id",
                table: "product_images",
                newName: "ix_product_images_product_id");

            migrationBuilder.RenameIndex(
                name: "IX_category_attribute_links_attribute_id",
                table: "category_attribute_links",
                newName: "ix_category_attribute_links_attribute_id");

            migrationBuilder.RenameIndex(
                name: "IX_categories_parent_category_id",
                table: "categories",
                newName: "ix_categories_parent_category_id");

            migrationBuilder.RenameIndex(
                name: "IX_attribute_values_attribute_id",
                table: "attribute_values",
                newName: "ix_attribute_values_attribute_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "ix_product_images_product_id",
                table: "product_images",
                newName: "IX_product_images_product_id");

            migrationBuilder.RenameIndex(
                name: "ix_category_attribute_links_attribute_id",
                table: "category_attribute_links",
                newName: "IX_category_attribute_links_attribute_id");

            migrationBuilder.RenameIndex(
                name: "ix_categories_parent_category_id",
                table: "categories",
                newName: "IX_categories_parent_category_id");

            migrationBuilder.RenameIndex(
                name: "ix_attribute_values_attribute_id",
                table: "attribute_values",
                newName: "IX_attribute_values_attribute_id");
        }
    }
}
