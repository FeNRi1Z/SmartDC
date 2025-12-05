using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignkeyRackPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages");

            migrationBuilder.AlterColumn<Guid>(
                name: "rack_id",
                table: "RackPackages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "package_id",
                table: "RackPackages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages");

            migrationBuilder.DropColumn(
                name: "package_id",
                table: "RackPackages");

            migrationBuilder.AlterColumn<Guid>(
                name: "rack_id",
                table: "RackPackages",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id");
        }
    }
}
