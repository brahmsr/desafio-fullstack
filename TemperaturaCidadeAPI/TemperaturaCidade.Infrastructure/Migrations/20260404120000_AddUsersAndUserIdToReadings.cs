using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TemperaturaCidade.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersAndUserIdToReadings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_users_Email",
                table: "users",
                column: "Email",
                unique: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "weather_readings",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_weather_readings_UserId",
                table: "weather_readings",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_weather_readings_users_UserId",
                table: "weather_readings",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_weather_readings_users_UserId",
                table: "weather_readings");

            migrationBuilder.DropIndex(
                name: "IX_weather_readings_UserId",
                table: "weather_readings");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "weather_readings");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
