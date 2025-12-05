using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignKeySomeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Rooms_room_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Users_user_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePackages_ServiceTypes_service_type_id",
                table: "ServicePackages");

            migrationBuilder.AlterColumn<Guid>(
                name: "service_type_id",
                table: "ServicePackages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "Racks",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "room_id",
                table: "Racks",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Racks_Rooms_room_id",
                table: "Racks",
                column: "room_id",
                principalTable: "Rooms",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Racks_Users_user_id",
                table: "Racks",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePackages_ServiceTypes_service_type_id",
                table: "ServicePackages",
                column: "service_type_id",
                principalTable: "ServiceTypes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Rooms_room_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Users_user_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePackages_ServiceTypes_service_type_id",
                table: "ServicePackages");

            migrationBuilder.AlterColumn<Guid>(
                name: "service_type_id",
                table: "ServicePackages",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "user_id",
                table: "Racks",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "room_id",
                table: "Racks",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_Racks_Rooms_room_id",
                table: "Racks",
                column: "room_id",
                principalTable: "Rooms",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_Racks_Users_user_id",
                table: "Racks",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePackages_ServiceTypes_service_type_id",
                table: "ServicePackages",
                column: "service_type_id",
                principalTable: "ServiceTypes",
                principalColumn: "id");
        }
    }
}
