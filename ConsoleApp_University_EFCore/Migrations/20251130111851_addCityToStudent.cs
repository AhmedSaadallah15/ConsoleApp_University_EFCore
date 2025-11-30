using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp_University_EFCore.Migrations
{
    /// <inheritdoc />
    public partial class addCityToStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Student",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "Student");
        }
    }
}
