using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MockZStore.Modules.Identity.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNormalizedNameForRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3e85a18d-3d83-447c-a334-3e1a57d9c54e",
                column: "NormalizedName",
                value: "ADMIN");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3e85a18d-3d83-447c-a334-3e1a57d9c54f",
                column: "NormalizedName",
                value: "MANAGE_USER");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3e85a18d-3d83-447c-a334-3e1a57d9c54e",
                column: "NormalizedName",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3e85a18d-3d83-447c-a334-3e1a57d9c54f",
                column: "NormalizedName",
                value: null);
        }
    }
}
