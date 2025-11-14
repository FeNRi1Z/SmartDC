using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class ChangeToJsonConfigForSensors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "lower_threshold",
                table: "Sensors");

            migrationBuilder.DropColumn(
                name: "upper_threshold",
                table: "Sensors");

            migrationBuilder.AddColumn<string>(
                name: "config",
                table: "Sensors",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "config",
                table: "Sensors");

            migrationBuilder.AddColumn<float>(
                name: "lower_threshold",
                table: "Sensors",
                type: "real",
                nullable: true);

            migrationBuilder.AddColumn<float>(
                name: "upper_threshold",
                table: "Sensors",
                type: "real",
                nullable: true);
        }
    }
}
