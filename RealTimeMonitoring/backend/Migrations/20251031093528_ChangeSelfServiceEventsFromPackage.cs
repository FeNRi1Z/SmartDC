using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSelfServiceEventsFromPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfServiceEvents_RackPackages_from_package_id",
                table: "SelfServiceEvents");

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

            migrationBuilder.AddForeignKey(
                name: "FK_SelfServiceEvents_RackPackages_from_package_id",
                table: "SelfServiceEvents",
                column: "from_package_id",
                principalTable: "RackPackages",
                principalColumn: "id");
        }
    }
}
