using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddFkinEvent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfServiceEvents_Racks_rack_id",
                table: "SelfServiceEvents");

            migrationBuilder.AlterColumn<Guid>(
                name: "rack_id",
                table: "SelfServiceEvents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SelfServiceEvents_Racks_rack_id",
                table: "SelfServiceEvents",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfServiceEvents_Racks_rack_id",
                table: "SelfServiceEvents");

            migrationBuilder.AlterColumn<Guid>(
                name: "rack_id",
                table: "SelfServiceEvents",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfServiceEvents_Racks_rack_id",
                table: "SelfServiceEvents",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id");
        }
    }
}
