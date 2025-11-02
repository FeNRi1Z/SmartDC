using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class RemoveServiceTypeFromRackPackages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServiceTypes_service_type_id",
                table: "RackPackages");

            migrationBuilder.DropIndex(
                name: "IX_RackPackages_service_type_id",
                table: "RackPackages");

            migrationBuilder.DropColumn(
                name: "service_type_id",
                table: "RackPackages");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
