using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PulseMonitor.Api.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureRetryCount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RetryCount",
                schema: "public",
                table: "monitors",
                newName: "retry_count");

            migrationBuilder.AlterColumn<int>(
                name: "retry_count",
                schema: "public",
                table: "monitors",
                type: "integer",
                nullable: false,
                defaultValue: 3,
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "retry_count",
                schema: "public",
                table: "monitors",
                newName: "RetryCount");

            migrationBuilder.AlterColumn<int>(
                name: "RetryCount",
                schema: "public",
                table: "monitors",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 3);
        }
    }
}
