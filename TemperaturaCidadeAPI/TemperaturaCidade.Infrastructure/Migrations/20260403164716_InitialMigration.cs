using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemperaturaCidade.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "weather_readings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    City = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: true),
                    Longitude = table.Column<double>(type: "double precision", nullable: true),
                    Temperature = table.Column<decimal>(type: "numeric", nullable: false),
                    Unit = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_weather_readings", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_weather_readings_City_RecordedAt",
                table: "weather_readings",
                columns: new[] { "City", "RecordedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_weather_readings_Latitude_Longitude_RecordedAt",
                table: "weather_readings",
                columns: new[] { "Latitude", "Longitude", "RecordedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "weather_readings");
        }
    }
}
