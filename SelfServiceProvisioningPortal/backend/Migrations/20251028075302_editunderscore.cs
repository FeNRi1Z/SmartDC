using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class editunderscore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Rooms_Roomsid",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Users_Usersid",
                table: "Racks");

            migrationBuilder.RenameColumn(
                name: "Usersid",
                table: "Racks",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "Roomsid",
                table: "Racks",
                newName: "room_id");

            migrationBuilder.RenameIndex(
                name: "IX_Racks_Usersid",
                table: "Racks",
                newName: "IX_Racks_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_Racks_Roomsid",
                table: "Racks",
                newName: "IX_Racks_room_id");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Rooms_room_id",
                table: "Racks");

            migrationBuilder.DropForeignKey(
                name: "FK_Racks_Users_user_id",
                table: "Racks");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "Racks",
                newName: "Usersid");

            migrationBuilder.RenameColumn(
                name: "room_id",
                table: "Racks",
                newName: "Roomsid");

            migrationBuilder.RenameIndex(
                name: "IX_Racks_user_id",
                table: "Racks",
                newName: "IX_Racks_Usersid");

            migrationBuilder.RenameIndex(
                name: "IX_Racks_room_id",
                table: "Racks",
                newName: "IX_Racks_Roomsid");

            migrationBuilder.AddForeignKey(
                name: "FK_Racks_Rooms_Roomsid",
                table: "Racks",
                column: "Roomsid",
                principalTable: "Rooms",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_Racks_Users_Usersid",
                table: "Racks",
                column: "Usersid",
                principalTable: "Users",
                principalColumn: "id");
        }
    }
}
