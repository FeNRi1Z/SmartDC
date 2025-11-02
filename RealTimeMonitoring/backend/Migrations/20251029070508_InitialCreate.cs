using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
   /// <inheritdoc />
   public partial class InitialCreate : Migration
   {
      /// <inheritdoc />
      protected override void Up(MigrationBuilder migrationBuilder)
      {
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
             name: "Racks",
             columns: table => new
             {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                rack_name = table.Column<string>(type: "text", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: true),
                room_id = table.Column<Guid>(type: "uuid", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
             },
             constraints: table =>
             {
                table.PrimaryKey("PK_Racks", x => x.id);
                table.ForeignKey(
                       name: "FK_Racks_Rooms_room_id",
                       column: x => x.room_id,
                       principalTable: "Rooms",
                       principalColumn: "id");
                table.ForeignKey(
                       name: "FK_Racks_Users_user_id",
                       column: x => x.user_id,
                       principalTable: "Users",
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
             name: "RackPackages",
             columns: table => new
             {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                rack_id = table.Column<Guid>(type: "uuid", nullable: true),
                packages_id = table.Column<Guid>(type: "uuid", nullable: true),
                service_type_id = table.Column<Guid>(type: "uuid", nullable: true)
             },
             constraints: table =>
             {
                table.PrimaryKey("PK_RackPackages", x => x.id);
                table.ForeignKey(
                       name: "FK_RackPackages_Racks_rack_id",
                       column: x => x.rack_id,
                       principalTable: "Racks",
                       principalColumn: "id");
                table.ForeignKey(
                       name: "FK_RackPackages_ServicePackages_packages_id",
                       column: x => x.packages_id,
                       principalTable: "ServicePackages",
                       principalColumn: "id");
                table.ForeignKey(
                       name: "FK_RackPackages_ServiceTypes_service_type_id",
                       column: x => x.service_type_id,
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
             name: "IX_RackPackages_packages_id",
             table: "RackPackages",
             column: "packages_id");

         migrationBuilder.CreateIndex(
             name: "IX_RackPackages_rack_id",
             table: "RackPackages",
             column: "rack_id");

         migrationBuilder.CreateIndex(
             name: "IX_RackPackages_service_type_id",
             table: "RackPackages",
             column: "service_type_id");

         migrationBuilder.CreateIndex(
             name: "IX_Racks_room_id",
             table: "Racks",
             column: "room_id");

         migrationBuilder.CreateIndex(
             name: "IX_Racks_user_id",
             table: "Racks",
             column: "user_id");

         migrationBuilder.CreateIndex(
             name: "IX_ReportSchedules_report_id",
             table: "ReportSchedules",
             column: "report_id");

         migrationBuilder.CreateIndex(
             name: "IX_ReportSchedules_user_id",
             table: "ReportSchedules",
             column: "user_id");

         migrationBuilder.CreateIndex(
             name: "IX_ResourceUsages_Racksid",
             table: "ResourceUsages",
             column: "Racksid");

         migrationBuilder.CreateIndex(
             name: "IX_ResourceUsages_ServiceTypesid",
             table: "ResourceUsages",
             column: "ServiceTypesid");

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

         migrationBuilder.CreateIndex(
             name: "IX_ServicePackages_ServiceTypesid",
             table: "ServicePackages",
             column: "ServiceTypesid");
      }

      /// <inheritdoc />
      protected override void Down(MigrationBuilder migrationBuilder)
      {
         migrationBuilder.DropTable(
             name: "AlertUsers");

         migrationBuilder.DropTable(
             name: "ClientEmails");

         migrationBuilder.DropTable(
             name: "FetchingInterval");

         migrationBuilder.DropTable(
             name: "ReportSchedules");

         migrationBuilder.DropTable(
             name: "ResourceUsages");

         migrationBuilder.DropTable(
             name: "SelfServiceEvents");

         migrationBuilder.DropTable(
             name: "SensorData");

         migrationBuilder.DropTable(
             name: "SensorEvents");

         migrationBuilder.DropTable(
             name: "ReportTemplate");

         migrationBuilder.DropTable(
             name: "RackPackages");

         migrationBuilder.DropTable(
             name: "EventTypes");

         migrationBuilder.DropTable(
             name: "Sensors");

         migrationBuilder.DropTable(
             name: "Racks");

         migrationBuilder.DropTable(
             name: "ServicePackages");

         migrationBuilder.DropTable(
             name: "Equipments");

         migrationBuilder.DropTable(
             name: "SensorTypes");

         migrationBuilder.DropTable(
             name: "Users");

         migrationBuilder.DropTable(
             name: "ServiceTypes");

         migrationBuilder.DropTable(
             name: "EquipmentTypes");

         migrationBuilder.DropTable(
             name: "Rooms");
      }
   }
}
