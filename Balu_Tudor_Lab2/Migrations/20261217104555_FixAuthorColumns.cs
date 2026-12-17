using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Balu_Tudor_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class FixAuthorColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Publisher",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Publisher",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Publisher");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Publisher");
        }
    }
}
