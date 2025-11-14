using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddLowerThresholdForSensors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "threshold",
                table: "Sensors",
                newName: "upper_threshold");

            migrationBuilder.AddColumn<float>(
                name: "lower_threshold",
                table: "Sensors",
                type: "real",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "lower_threshold",
                table: "Sensors");

            migrationBuilder.RenameColumn(
                name: "upper_threshold",
                table: "Sensors",
                newName: "threshold");
        }
    }
}
