using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class MoveDataUnitToSensorTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "data_unit",
                table: "Sensors");

            migrationBuilder.AddColumn<string>(
                name: "data_unit",
                table: "SensorTypes",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "data_unit",
                table: "SensorTypes");

            migrationBuilder.AddColumn<string>(
                name: "data_unit",
                table: "Sensors",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
