using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class ChangeFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SensorData_Sensors_sensor_id",
                table: "SensorData");

            migrationBuilder.DropForeignKey(
                name: "FK_SensorEvents_EventTypes_event_type_id",
                table: "SensorEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_SensorEvents_Sensors_sensor_id",
                table: "SensorEvents");

            migrationBuilder.AlterColumn<Guid>(
                name: "sensor_id",
                table: "SensorEvents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "event_type_id",
                table: "SensorEvents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "sensor_id",
                table: "SensorData",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SensorData_Sensors_sensor_id",
                table: "SensorData",
                column: "sensor_id",
                principalTable: "Sensors",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SensorEvents_EventTypes_event_type_id",
                table: "SensorEvents",
                column: "event_type_id",
                principalTable: "EventTypes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SensorEvents_Sensors_sensor_id",
                table: "SensorEvents",
                column: "sensor_id",
                principalTable: "Sensors",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SensorData_Sensors_sensor_id",
                table: "SensorData");

            migrationBuilder.DropForeignKey(
                name: "FK_SensorEvents_EventTypes_event_type_id",
                table: "SensorEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_SensorEvents_Sensors_sensor_id",
                table: "SensorEvents");

            migrationBuilder.AlterColumn<Guid>(
                name: "sensor_id",
                table: "SensorEvents",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "event_type_id",
                table: "SensorEvents",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "sensor_id",
                table: "SensorData",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_SensorData_Sensors_sensor_id",
                table: "SensorData",
                column: "sensor_id",
                principalTable: "Sensors",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_SensorEvents_EventTypes_event_type_id",
                table: "SensorEvents",
                column: "event_type_id",
                principalTable: "EventTypes",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_SensorEvents_Sensors_sensor_id",
                table: "SensorEvents",
                column: "sensor_id",
                principalTable: "Sensors",
                principalColumn: "id");
        }
    }
}
