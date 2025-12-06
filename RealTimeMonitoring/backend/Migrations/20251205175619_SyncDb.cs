using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class SyncDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Rooms_room_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Users_user_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUsages_Racks_Racksid",
                table: "ResourceUsages");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUsages_ServiceTypes_ServiceTypesid",
                table: "ResourceUsages");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePackages_ServiceTypes_ServiceTypesid",
                table: "ServicePackages");

            migrationBuilder.DropIndex(
                name: "IX_ServicePackages_ServiceTypesid",
                table: "ServicePackages");

            migrationBuilder.DropColumn(
                name: "ServiceTypesid",
                table: "ServicePackages");

            migrationBuilder.RenameColumn(
                name: "ServiceTypesid",
                table: "ResourceUsages",
                newName: "service_type_id");

            migrationBuilder.RenameColumn(
                name: "Racksid",
                table: "ResourceUsages",
                newName: "rack_id");

            migrationBuilder.RenameIndex(
                name: "IX_ResourceUsages_ServiceTypesid",
                table: "ResourceUsages",
                newName: "IX_ResourceUsages_service_type_id");

            migrationBuilder.RenameIndex(
                name: "IX_ResourceUsages_Racksid",
                table: "ResourceUsages",
                newName: "IX_ResourceUsages_rack_id");

            migrationBuilder.AddColumn<Guid>(
                name: "service_type_id",
                table: "ServicePackages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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

            migrationBuilder.AlterColumn<Guid>(
                name: "rack_id",
                table: "RackPackages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "packages_id",
                table: "RackPackages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServicePackages_service_type_id",
                table: "ServicePackages",
                column: "service_type_id");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages",
                column: "packages_id",
                principalTable: "ServicePackages",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_ResourceUsages_Racks_rack_id",
                table: "ResourceUsages",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceUsages_ServiceTypes_service_type_id",
                table: "ResourceUsages",
                column: "service_type_id",
                principalTable: "ServiceTypes",
                principalColumn: "id");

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
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Rooms_room_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Users_user_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUsages_Racks_rack_id",
                table: "ResourceUsages");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUsages_ServiceTypes_service_type_id",
                table: "ResourceUsages");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePackages_ServiceTypes_service_type_id",
                table: "ServicePackages");

            migrationBuilder.DropIndex(
                name: "IX_ServicePackages_service_type_id",
                table: "ServicePackages");

            migrationBuilder.DropColumn(
                name: "service_type_id",
                table: "ServicePackages");

            migrationBuilder.RenameColumn(
                name: "service_type_id",
                table: "ResourceUsages",
                newName: "ServiceTypesid");

            migrationBuilder.RenameColumn(
                name: "rack_id",
                table: "ResourceUsages",
                newName: "Racksid");

            migrationBuilder.RenameIndex(
                name: "IX_ResourceUsages_service_type_id",
                table: "ResourceUsages",
                newName: "IX_ResourceUsages_ServiceTypesid");

            migrationBuilder.RenameIndex(
                name: "IX_ResourceUsages_rack_id",
                table: "ResourceUsages",
                newName: "IX_ResourceUsages_Racksid");

            migrationBuilder.AddColumn<Guid>(
                name: "ServiceTypesid",
                table: "ServicePackages",
                type: "uuid",
                nullable: true);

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

            migrationBuilder.AlterColumn<Guid>(
                name: "rack_id",
                table: "RackPackages",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<Guid>(
                name: "packages_id",
                table: "RackPackages",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateIndex(
                name: "IX_ServicePackages_ServiceTypesid",
                table: "ServicePackages",
                column: "ServiceTypesid");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages",
                column: "packages_id",
                principalTable: "ServicePackages",
                principalColumn: "id");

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
                name: "FK_ResourceUsages_Racks_Racksid",
                table: "ResourceUsages",
                column: "Racksid",
                principalTable: "Racks",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceUsages_ServiceTypes_ServiceTypesid",
                table: "ResourceUsages",
                column: "ServiceTypesid",
                principalTable: "ServiceTypes",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServicePackages_ServiceTypes_ServiceTypesid",
                table: "ServicePackages",
                column: "ServiceTypesid",
                principalTable: "ServiceTypes",
                principalColumn: "id");
        }
    }
}
