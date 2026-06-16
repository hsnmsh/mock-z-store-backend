using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MockZStore.Modules.Inventory.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddImagesColumnToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Images",
                schema: "Inventory",
                table: "Product",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Images",
                schema: "Inventory",
                table: "Product");
        }
    }
}
