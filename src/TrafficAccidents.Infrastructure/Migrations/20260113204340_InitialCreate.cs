using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrafficAccidents.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "accidents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EventDateTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Department = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    City = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    AccidentType = table.Column<int>(type: "integer", nullable: false),
                    VehiclesInvolved = table.Column<int>(type: "integer", nullable: false),
                    Victims = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accidents", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_accidents_Department",
                table: "accidents",
                column: "Department");

            migrationBuilder.CreateIndex(
                name: "IX_accidents_EventDateTime",
                table: "accidents",
                column: "EventDateTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "accidents");
        }
    }
}
