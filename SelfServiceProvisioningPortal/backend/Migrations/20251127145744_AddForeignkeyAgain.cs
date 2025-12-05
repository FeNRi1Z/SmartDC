using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignkeyAgain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages");

            migrationBuilder.DropColumn(
                name: "package_id",
                table: "RackPackages");

            migrationBuilder.AlterColumn<Guid>(
                name: "packages_id",
                table: "RackPackages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages",
                column: "packages_id",
                principalTable: "ServicePackages",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages");

            migrationBuilder.AlterColumn<Guid>(
                name: "packages_id",
                table: "RackPackages",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "package_id",
                table: "RackPackages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages",
                column: "packages_id",
                principalTable: "ServicePackages",
                principalColumn: "id");
        }
    }
}
