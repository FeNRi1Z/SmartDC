using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class DeleteServiceTypeFromRackPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServiceTypes_service_type_id",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_SelfServiceEvents_RackPackages_from_package_id",
                table: "SelfServiceEvents");

            migrationBuilder.DropIndex(
                name: "IX_RackPackages_service_type_id",
                table: "RackPackages");

            migrationBuilder.DropColumn(
                name: "service_type_id",
                table: "RackPackages");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfServiceEvents_ServicePackages_from_package_id",
                table: "SelfServiceEvents",
                column: "from_package_id",
                principalTable: "ServicePackages",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfServiceEvents_ServicePackages_from_package_id",
                table: "SelfServiceEvents");

            migrationBuilder.AddColumn<Guid>(
                name: "service_type_id",
                table: "RackPackages",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RackPackages_service_type_id",
                table: "RackPackages",
                column: "service_type_id");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServiceTypes_service_type_id",
                table: "RackPackages",
                column: "service_type_id",
                principalTable: "ServiceTypes",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfServiceEvents_RackPackages_from_package_id",
                table: "SelfServiceEvents",
                column: "from_package_id",
                principalTable: "RackPackages",
                principalColumn: "id");
        }
    }
}
