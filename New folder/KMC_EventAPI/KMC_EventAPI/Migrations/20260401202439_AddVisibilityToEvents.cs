using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KMC_EventAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddVisibilityToEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Visibility",
                table: "Events",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Visibility",
                table: "Events");
        }
    }
}
