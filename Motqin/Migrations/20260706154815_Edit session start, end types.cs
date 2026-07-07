using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Motqin.Migrations
{
    /// <inheritdoc />
    public partial class Editsessionstartendtypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "PlannedDate",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "PlannedEndTime",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "PlannedStartTime",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "StudySessions");

            migrationBuilder.AddColumn<DateTime>(
                name: "End",
                table: "StudySessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedEnd",
                table: "StudySessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedStart",
                table: "StudySessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "Start",
                table: "StudySessions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "End",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "PlannedEnd",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "PlannedStart",
                table: "StudySessions");

            migrationBuilder.DropColumn(
                name: "Start",
                table: "StudySessions");

            migrationBuilder.AddColumn<DateOnly>(
                name: "Date",
                table: "StudySessions",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "EndTime",
                table: "StudySessions",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<DateOnly>(
                name: "PlannedDate",
                table: "StudySessions",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "PlannedEndTime",
                table: "StudySessions",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "PlannedStartTime",
                table: "StudySessions",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "StartTime",
                table: "StudySessions",
                type: "time",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));
        }
    }
}
