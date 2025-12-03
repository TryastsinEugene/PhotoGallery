using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PhotoGallery.Migrations
{
    /// <inheritdoc />
    public partial class RemoveImageName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c6b8c585-71f7-4642-9335-7201df9e3efc");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ca277a20-007e-4f92-845b-c0de958b6817");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Images");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "109b6409-ea66-4343-a266-2ffb94218eb8", null, "Admin", "ADMIN" },
                    { "37be561a-aa0e-4525-ae9f-f339d2dde6ac", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "109b6409-ea66-4343-a266-2ffb94218eb8");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "37be561a-aa0e-4525-ae9f-f339d2dde6ac");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Images",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "c6b8c585-71f7-4642-9335-7201df9e3efc", null, "User", "USER" },
                    { "ca277a20-007e-4f92-845b-c0de958b6817", null, "Admin", "ADMIN" }
                });
        }
    }
}
