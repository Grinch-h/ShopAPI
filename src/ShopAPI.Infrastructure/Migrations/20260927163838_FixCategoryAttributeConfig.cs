using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixCategoryAttributeConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_category_attributes",
                table: "category_attributes");

            migrationBuilder.AddPrimaryKey(
                name: "pk_category_attributes",
                table: "category_attributes",
                column: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "pk_category_attributes",
                table: "category_attributes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_category_attributes",
                table: "category_attributes",
                column: "id");
        }
    }
}
