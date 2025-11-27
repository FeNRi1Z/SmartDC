using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddFKForAlertUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AlertUsers_SensorTypes_sensor_type_id",
                table: "AlertUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertUsers_Users_user_id",
                table: "AlertUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "AlertUsers",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "sensor_type_id",
                table: "AlertUsers",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertUsers_SensorTypes_sensor_type_id",
                table: "AlertUsers",
                column: "sensor_type_id",
                principalTable: "SensorTypes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AlertUsers_Users_user_id",
                table: "AlertUsers",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AlertUsers_SensorTypes_sensor_type_id",
                table: "AlertUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AlertUsers_Users_user_id",
                table: "AlertUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "AlertUsers",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "sensor_type_id",
                table: "AlertUsers",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_AlertUsers_SensorTypes_sensor_type_id",
                table: "AlertUsers",
                column: "sensor_type_id",
                principalTable: "SensorTypes",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_AlertUsers_Users_user_id",
                table: "AlertUsers",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id");
        }
    }
}
