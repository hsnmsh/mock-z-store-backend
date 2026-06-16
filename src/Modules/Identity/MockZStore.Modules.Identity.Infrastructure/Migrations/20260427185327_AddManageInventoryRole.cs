using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MockZStore.Modules.Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddManageInventoryRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "779da4f1-108c-4fb9-9623-b2727053ad6a", "779da4f1-108c-4fb9-9623-b2727053ad6a", "manage_inventory", "MANAGE_INVENTORY" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "779da4f1-108c-4fb9-9623-b2727053ad6a");
        }
    }
}
