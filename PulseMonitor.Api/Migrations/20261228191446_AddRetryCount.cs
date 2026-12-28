using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PulseMonitor.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddRetryCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RetryCount",
                schema: "public",
                table: "monitors",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RetryCount",
                schema: "public",
                table: "monitors");
        }
    }
}
