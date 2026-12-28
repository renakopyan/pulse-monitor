using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PulseMonitor.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTimeoutSeconds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "timeout_seconds",
                schema: "public",
                table: "monitors",
                type: "integer",
                nullable: false,
                defaultValue: 10);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "timeout_seconds",
                schema: "public",
                table: "monitors");
        }
    }
}
