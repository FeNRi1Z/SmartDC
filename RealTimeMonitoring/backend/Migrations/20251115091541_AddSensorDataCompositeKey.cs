using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddSensorDataCompositeKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SensorData",
                table: "SensorData");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SensorData",
                table: "SensorData",
                columns: new[] { "id", "timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_SensorData_timestamp",
                table: "SensorData",
                column: "timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SensorData",
                table: "SensorData");

            migrationBuilder.DropIndex(
                name: "IX_SensorData_timestamp",
                table: "SensorData");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SensorData",
                table: "SensorData",
                column: "id");
        }
    }
}
