using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddAllTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_Racks_Racksid",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServicePackages_ServicePackagesid",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServiceTypes_ServiceTypesid",
                table: "RackPackages");

            migrationBuilder.RenameColumn(
                name: "ServiceTypesid",
                table: "RackPackages",
                newName: "service_type_id");

            migrationBuilder.RenameColumn(
                name: "ServicePackagesid",
                table: "RackPackages",
                newName: "rack_id");

            migrationBuilder.RenameColumn(
                name: "Racksid",
                table: "RackPackages",
                newName: "packages_id");

            migrationBuilder.RenameIndex(
                name: "IX_RackPackages_ServiceTypesid",
                table: "RackPackages",
                newName: "IX_RackPackages_service_type_id");

            migrationBuilder.RenameIndex(
                name: "IX_RackPackages_ServicePackagesid",
                table: "RackPackages",
                newName: "IX_RackPackages_rack_id");

            migrationBuilder.RenameIndex(
                name: "IX_RackPackages_Racksid",
                table: "RackPackages",
                newName: "IX_RackPackages_packages_id");

            migrationBuilder.CreateTable(
                name: "ClientEmails",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    email = table.Column<string>(type: "text", nullable: false),
                    is_selected = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientEmails", x => x.id);
                    table.ForeignKey(
                        name: "FK_ClientEmails_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "EquipmentTypes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentTypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "EventTypes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventTypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FetchingInterval",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    interval = table.Column<int>(type: "integer", nullable: false),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FetchingInterval", x => x.id);
                    table.ForeignKey(
                        name: "FK_FetchingInterval_Users_updated_by_id",
                        column: x => x.updated_by_id,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ReportTemplate",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_name = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportTemplate", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "SelfServiceEvents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    from_package_id = table.Column<Guid>(type: "uuid", nullable: true),
                    to_package_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SelfServiceEvents", x => x.id);
                    table.ForeignKey(
                        name: "FK_SelfServiceEvents_RackPackages_from_package_id",
                        column: x => x.from_package_id,
                        principalTable: "RackPackages",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_SelfServiceEvents_ServicePackages_to_package_id",
                        column: x => x.to_package_id,
                        principalTable: "ServicePackages",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_SelfServiceEvents_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "SensorTypes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type_name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorTypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Equipments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_name = table.Column<string>(type: "text", nullable: false),
                    equipment_type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    room_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    ip_address = table.Column<string>(type: "text", nullable: false),
                    unit_id = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipments", x => x.id);
                    table.ForeignKey(
                        name: "FK_Equipments_EquipmentTypes_equipment_type_id",
                        column: x => x.equipment_type_id,
                        principalTable: "EquipmentTypes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Equipments_Rooms_room_id",
                        column: x => x.room_id,
                        principalTable: "Rooms",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ReportSchedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    schedule = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportSchedules", x => x.id);
                    table.ForeignKey(
                        name: "FK_ReportSchedules_ReportTemplate_report_id",
                        column: x => x.report_id,
                        principalTable: "ReportTemplate",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ReportSchedules_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "AlertUsers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sensor_type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertUsers", x => x.id);
                    table.ForeignKey(
                        name: "FK_AlertUsers_SensorTypes_sensor_type_id",
                        column: x => x.sensor_type_id,
                        principalTable: "SensorTypes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_AlertUsers_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Sensors",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sensor_name = table.Column<string>(type: "text", nullable: false),
                    sensor_type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    register = table.Column<int>(type: "integer", nullable: false),
                    func_code = table.Column<int>(type: "integer", nullable: false),
                    read_num = table.Column<int>(type: "integer", nullable: false),
                    data_unit = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sensors", x => x.id);
                    table.ForeignKey(
                        name: "FK_Sensors_Equipments_equipment_id",
                        column: x => x.equipment_id,
                        principalTable: "Equipments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Sensors_SensorTypes_sensor_type_id",
                        column: x => x.sensor_type_id,
                        principalTable: "SensorTypes",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "SensorData",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    sensor_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value = table.Column<float>(type: "real", nullable: false),
                    timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorData", x => x.id);
                    table.ForeignKey(
                        name: "FK_SensorData_Sensors_sensor_id",
                        column: x => x.sensor_id,
                        principalTable: "Sensors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "SensorEvents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    sensor_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_type_id = table.Column<Guid>(type: "uuid", nullable: true),
                    event_details = table.Column<string>(type: "text", nullable: false),
                    timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorEvents", x => x.id);
                    table.ForeignKey(
                        name: "FK_SensorEvents_EventTypes_event_type_id",
                        column: x => x.event_type_id,
                        principalTable: "EventTypes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_SensorEvents_Sensors_sensor_id",
                        column: x => x.sensor_id,
                        principalTable: "Sensors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AlertUsers_sensor_type_id",
                table: "AlertUsers",
                column: "sensor_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_AlertUsers_user_id",
                table: "AlertUsers",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_ClientEmails_user_id",
                table: "ClientEmails",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_equipment_type_id",
                table: "Equipments",
                column: "equipment_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_room_id",
                table: "Equipments",
                column: "room_id");

            migrationBuilder.CreateIndex(
                name: "IX_FetchingInterval_updated_by_id",
                table: "FetchingInterval",
                column: "updated_by_id");

            migrationBuilder.CreateIndex(
                name: "IX_ReportSchedules_report_id",
                table: "ReportSchedules",
                column: "report_id");

            migrationBuilder.CreateIndex(
                name: "IX_ReportSchedules_user_id",
                table: "ReportSchedules",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_SelfServiceEvents_from_package_id",
                table: "SelfServiceEvents",
                column: "from_package_id");

            migrationBuilder.CreateIndex(
                name: "IX_SelfServiceEvents_to_package_id",
                table: "SelfServiceEvents",
                column: "to_package_id");

            migrationBuilder.CreateIndex(
                name: "IX_SelfServiceEvents_user_id",
                table: "SelfServiceEvents",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_SensorData_sensor_id",
                table: "SensorData",
                column: "sensor_id");

            migrationBuilder.CreateIndex(
                name: "IX_SensorEvents_event_type_id",
                table: "SensorEvents",
                column: "event_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_SensorEvents_sensor_id",
                table: "SensorEvents",
                column: "sensor_id");

            migrationBuilder.CreateIndex(
                name: "IX_Sensors_equipment_id",
                table: "Sensors",
                column: "equipment_id");

            migrationBuilder.CreateIndex(
                name: "IX_Sensors_sensor_type_id",
                table: "Sensors",
                column: "sensor_type_id");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages",
                column: "rack_id",
                principalTable: "Racks",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages",
                column: "packages_id",
                principalTable: "ServicePackages",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServiceTypes_service_type_id",
                table: "RackPackages",
                column: "service_type_id",
                principalTable: "ServiceTypes",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_Racks_rack_id",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServicePackages_packages_id",
                table: "RackPackages");

            migrationBuilder.DropForeignKey(
                name: "FK_RackPackages_ServiceTypes_service_type_id",
                table: "RackPackages");

            migrationBuilder.DropTable(
                name: "AlertUsers");

            migrationBuilder.DropTable(
                name: "ClientEmails");

            migrationBuilder.DropTable(
                name: "FetchingInterval");

            migrationBuilder.DropTable(
                name: "ReportSchedules");

            migrationBuilder.DropTable(
                name: "SelfServiceEvents");

            migrationBuilder.DropTable(
                name: "SensorData");

            migrationBuilder.DropTable(
                name: "SensorEvents");

            migrationBuilder.DropTable(
                name: "ReportTemplate");

            migrationBuilder.DropTable(
                name: "EventTypes");

            migrationBuilder.DropTable(
                name: "Sensors");

            migrationBuilder.DropTable(
                name: "Equipments");

            migrationBuilder.DropTable(
                name: "SensorTypes");

            migrationBuilder.DropTable(
                name: "EquipmentTypes");

            migrationBuilder.RenameColumn(
                name: "service_type_id",
                table: "RackPackages",
                newName: "ServiceTypesid");

            migrationBuilder.RenameColumn(
                name: "rack_id",
                table: "RackPackages",
                newName: "ServicePackagesid");

            migrationBuilder.RenameColumn(
                name: "packages_id",
                table: "RackPackages",
                newName: "Racksid");

            migrationBuilder.RenameIndex(
                name: "IX_RackPackages_service_type_id",
                table: "RackPackages",
                newName: "IX_RackPackages_ServiceTypesid");

            migrationBuilder.RenameIndex(
                name: "IX_RackPackages_rack_id",
                table: "RackPackages",
                newName: "IX_RackPackages_ServicePackagesid");

            migrationBuilder.RenameIndex(
                name: "IX_RackPackages_packages_id",
                table: "RackPackages",
                newName: "IX_RackPackages_Racksid");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_Racks_Racksid",
                table: "RackPackages",
                column: "Racksid",
                principalTable: "Racks",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServicePackages_ServicePackagesid",
                table: "RackPackages",
                column: "ServicePackagesid",
                principalTable: "ServicePackages",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_RackPackages_ServiceTypes_ServiceTypesid",
                table: "RackPackages",
                column: "ServiceTypesid",
                principalTable: "ServiceTypes",
                principalColumn: "id");
        }
    }
}
