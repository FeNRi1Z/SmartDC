using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddRackIDToEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "rack_id",
                table: "SelfServiceEvents",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SelfServiceEvents_rack_id",
                table: "SelfServiceEvents",
                column: "rack_id");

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

            migrationBuilder.DropIndex(
                name: "IX_SelfServiceEvents_rack_id",
                table: "SelfServiceEvents");

            migrationBuilder.DropColumn(
                name: "rack_id",
                table: "SelfServiceEvents");
        }
    }
}
