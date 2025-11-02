using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class ChangeName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUsages_Racks_Racksid",
                table: "ResourceUsages");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUsages_ServiceTypes_ServiceTypesid",
                table: "ResourceUsages");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePackages_ServiceTypes_ServiceTypesid",
                table: "ServicePackages");

            migrationBuilder.RenameColumn(
                name: "ServiceTypesid",
                table: "ServicePackages",
                newName: "service_type_id");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePackages_ServiceTypesid",
                table: "ServicePackages",
                newName: "IX_ServicePackages_service_type_id");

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
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUsages_Racks_rack_id",
                table: "ResourceUsages");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUsages_ServiceTypes_service_type_id",
                table: "ResourceUsages");

            migrationBuilder.DropForeignKey(
                name: "FK_ServicePackages_ServiceTypes_service_type_id",
                table: "ServicePackages");

            migrationBuilder.RenameColumn(
                name: "service_type_id",
                table: "ServicePackages",
                newName: "ServiceTypesid");

            migrationBuilder.RenameIndex(
                name: "IX_ServicePackages_service_type_id",
                table: "ServicePackages",
                newName: "IX_ServicePackages_ServiceTypesid");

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
