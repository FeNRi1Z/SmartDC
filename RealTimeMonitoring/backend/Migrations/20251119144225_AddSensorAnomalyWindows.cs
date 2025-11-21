using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddSensorAnomalyWindows : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SensorAnomalyWindows",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    anomaly_event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    value = table.Column<float>(type: "real", nullable: false),
                    uc_value = table.Column<float>(type: "real", nullable: false),
                    lc_value = table.Column<float>(type: "real", nullable: false),
                    baseline_mean = table.Column<float>(type: "real", nullable: false),
                    baseline_sigma = table.Column<float>(type: "real", nullable: false),
                    k = table.Column<float>(type: "real", nullable: false),
                    ucl = table.Column<float>(type: "real", nullable: false),
                    lcl = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SensorAnomalyWindows", x => x.id);
                    table.ForeignKey(
                        name: "FK_SensorAnomalyWindows_SensorEvents_anomaly_event_id",
                        column: x => x.anomaly_event_id,
                        principalTable: "SensorEvents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SensorAnomalyWindows_anomaly_event_id",
                table: "SensorAnomalyWindows",
                column: "anomaly_event_id");

            migrationBuilder.CreateIndex(
                name: "IX_SensorAnomalyWindows_timestamp",
                table: "SensorAnomalyWindows",
                column: "timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SensorAnomalyWindows");
        }
    }
}
