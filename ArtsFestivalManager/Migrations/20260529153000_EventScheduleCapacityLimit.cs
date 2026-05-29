using ArtsFestivalManager.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtsFestivalManager.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(AppDbContext))]
    [Migration("20260529153000_EventScheduleCapacityLimit")]
    public partial class EventScheduleCapacityLimit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CapacityLimit",
                table: "EventSchedules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_event_schedule_capacity_limit",
                table: "EventSchedules",
                sql: "\"CapacityLimit\" IS NULL OR \"CapacityLimit\" > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_event_schedule_capacity_limit",
                table: "EventSchedules");

            migrationBuilder.DropColumn(
                name: "CapacityLimit",
                table: "EventSchedules");
        }
    }
}
