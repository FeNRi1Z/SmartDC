using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddSelfServiceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    room_name = table.Column<string>(type: "text", nullable: false),
                    floor = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_name = table.Column<string>(type: "text", nullable: false),
                    unit = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    username = table.Column<string>(type: "text", nullable: false),
                    password_hash = table.Column<byte[]>(type: "bytea", nullable: false),
                    password_salt = table.Column<byte[]>(type: "bytea", nullable: false),
                    first_name = table.Column<string>(type: "text", nullable: false),
                    last_name = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<int>(type: "integer", nullable: false),
                    address = table.Column<string>(type: "text", nullable: false),
                    post_code = table.Column<string>(type: "text", nullable: false),
                    phone = table.Column<string>(type: "text", nullable: false),
                    line_oa_id = table.Column<string>(type: "text", nullable: false),
                    telegram_id = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ServicePackages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceTypesid = table.Column<Guid>(type: "uuid", nullable: true),
                    package_name = table.Column<string>(type: "text", nullable: false),
                    package_details = table.Column<string>(type: "text", nullable: false),
                    value = table.Column<string>(type: "text", nullable: false),
                    price = table.Column<float>(type: "real", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicePackages", x => x.id);
                    table.ForeignKey(
                        name: "FK_ServicePackages_ServiceTypes_ServiceTypesid",
                        column: x => x.ServiceTypesid,
                        principalTable: "ServiceTypes",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Racks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    rack_name = table.Column<string>(type: "text", nullable: false),
                    Usersid = table.Column<Guid>(type: "uuid", nullable: true),
                    Roomsid = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Racks", x => x.id);
                    table.ForeignKey(
                        name: "FK_Racks_Rooms_Roomsid",
                        column: x => x.Roomsid,
                        principalTable: "Rooms",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Racks_Users_Usersid",
                        column: x => x.Usersid,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "RackPackages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    Racksid = table.Column<Guid>(type: "uuid", nullable: true),
                    ServicePackagesid = table.Column<Guid>(type: "uuid", nullable: true),
                    ServiceTypesid = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RackPackages", x => x.id);
                    table.ForeignKey(
                        name: "FK_RackPackages_Racks_Racksid",
                        column: x => x.Racksid,
                        principalTable: "Racks",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_RackPackages_ServicePackages_ServicePackagesid",
                        column: x => x.ServicePackagesid,
                        principalTable: "ServicePackages",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_RackPackages_ServiceTypes_ServiceTypesid",
                        column: x => x.ServiceTypesid,
                        principalTable: "ServiceTypes",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ResourceUsages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    Racksid = table.Column<Guid>(type: "uuid", nullable: true),
                    ServiceTypesid = table.Column<Guid>(type: "uuid", nullable: true),
                    volume = table.Column<float>(type: "real", nullable: false),
                    timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceUsages", x => x.id);
                    table.ForeignKey(
                        name: "FK_ResourceUsages_Racks_Racksid",
                        column: x => x.Racksid,
                        principalTable: "Racks",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ResourceUsages_ServiceTypes_ServiceTypesid",
                        column: x => x.ServiceTypesid,
                        principalTable: "ServiceTypes",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RackPackages_Racksid",
                table: "RackPackages",
                column: "Racksid");

            migrationBuilder.CreateIndex(
                name: "IX_RackPackages_ServicePackagesid",
                table: "RackPackages",
                column: "ServicePackagesid");

            migrationBuilder.CreateIndex(
                name: "IX_RackPackages_ServiceTypesid",
                table: "RackPackages",
                column: "ServiceTypesid");

            migrationBuilder.CreateIndex(
                name: "IX_Racks_Roomsid",
                table: "Racks",
                column: "Roomsid");

            migrationBuilder.CreateIndex(
                name: "IX_Racks_Usersid",
                table: "Racks",
                column: "Usersid");

            migrationBuilder.CreateIndex(
                name: "IX_ResourceUsages_Racksid",
                table: "ResourceUsages",
                column: "Racksid");

            migrationBuilder.CreateIndex(
                name: "IX_ResourceUsages_ServiceTypesid",
                table: "ResourceUsages",
                column: "ServiceTypesid");

            migrationBuilder.CreateIndex(
                name: "IX_ServicePackages_ServiceTypesid",
                table: "ServicePackages",
                column: "ServiceTypesid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RackPackages");

            migrationBuilder.DropTable(
                name: "ResourceUsages");

            migrationBuilder.DropTable(
                name: "ServicePackages");

            migrationBuilder.DropTable(
                name: "Racks");

            migrationBuilder.DropTable(
                name: "ServiceTypes");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
