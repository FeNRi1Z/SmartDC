using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddNullabletoSomeData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfServiceEvents_Users_user_id",
                table: "SelfServiceEvents");

            migrationBuilder.DropColumn(
                name: "data_unit",
                table: "Sensors");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "SelfServiceEvents",
                newName: "rack_id");

            migrationBuilder.RenameIndex(
                name: "IX_SelfServiceEvents_user_id",
                table: "SelfServiceEvents",
                newName: "IX_SelfServiceEvents_rack_id");

            migrationBuilder.AddColumn<string>(
                name: "data_unit",
                table: "SensorTypes",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "register",
                table: "Sensors",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "read_num",
                table: "Sensors",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "func_code",
                table: "Sensors",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfServiceEvents_Racks_rack_id",
                table: "SelfServiceEvents",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfServiceEvents_Racks_rack_id",
                table: "SelfServiceEvents");

            migrationBuilder.DropColumn(
                name: "data_unit",
                table: "SensorTypes");

            migrationBuilder.RenameColumn(
                name: "rack_id",
                table: "SelfServiceEvents",
                newName: "user_id");

            migrationBuilder.RenameIndex(
                name: "IX_SelfServiceEvents_rack_id",
                table: "SelfServiceEvents",
                newName: "IX_SelfServiceEvents_user_id");

            migrationBuilder.AlterColumn<int>(
                name: "register",
                table: "Sensors",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "read_num",
                table: "Sensors",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "func_code",
                table: "Sensors",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "data_unit",
                table: "Sensors",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfServiceEvents_Users_user_id",
                table: "SelfServiceEvents",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id");
        }
    }
}
