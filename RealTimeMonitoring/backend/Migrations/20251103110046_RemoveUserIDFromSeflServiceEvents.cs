using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserIDFromSeflServiceEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SelfServiceEvents_Users_user_id",
                table: "SelfServiceEvents");

            migrationBuilder.DropIndex(
                name: "IX_SelfServiceEvents_user_id",
                table: "SelfServiceEvents");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "SelfServiceEvents");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "user_id",
                table: "SelfServiceEvents",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SelfServiceEvents_user_id",
                table: "SelfServiceEvents",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_SelfServiceEvents_Users_user_id",
                table: "SelfServiceEvents",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "id");
        }
    }
}
