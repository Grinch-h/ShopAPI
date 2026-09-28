using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ShopAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductsAndAttributeValues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "product_images",
                newName: "product_id");

            migrationBuilder.RenameIndex(
                name: "IX_product_images_ProductId",
                table: "product_images",
                newName: "IX_product_images_product_id");

            migrationBuilder.AlterColumn<int>(
                name: "product_id",
                table: "product_images",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "attribute_values",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    attribute_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    value_kind = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    value_bool = table.Column<bool>(type: "boolean", nullable: true),
                    value_decimal = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    value_text = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_attribute_values", x => x.id);
                    table.ForeignKey(
                        name: "fk_attribute_values_attribute",
                        column: x => x.attribute_id,
                        principalTable: "category_attributes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_attribute_values_product",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_attribute_values_attribute_id",
                table: "attribute_values",
                column: "attribute_id");

            migrationBuilder.CreateIndex(
                name: "ux_attribute_values_product_attribute",
                table: "attribute_values",
                columns: new[] { "product_id", "attribute_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "attribute_values");

            migrationBuilder.RenameColumn(
                name: "product_id",
                table: "product_images",
                newName: "ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_product_images_product_id",
                table: "product_images",
                newName: "IX_product_images_ProductId");

            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "product_images",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
