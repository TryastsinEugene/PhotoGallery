using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PhotoGallery.Migrations
{
    /// <inheritdoc />
    public partial class SmallChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "109b6409-ea66-4343-a266-2ffb94218eb8");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "37be561a-aa0e-4525-ae9f-f339d2dde6ac");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "73577d3d-2c83-4495-a013-bac527ac3ea9", null, "Admin", "ADMIN" },
                    { "ace87541-a6f0-4c7e-92b3-faa442dfa51d", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "73577d3d-2c83-4495-a013-bac527ac3ea9");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ace87541-a6f0-4c7e-92b3-faa442dfa51d");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "109b6409-ea66-4343-a266-2ffb94218eb8", null, "Admin", "ADMIN" },
                    { "37be561a-aa0e-4525-ae9f-f339d2dde6ac", null, "User", "USER" }
                });
        }
    }
}
