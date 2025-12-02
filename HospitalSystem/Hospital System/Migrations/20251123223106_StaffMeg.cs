using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital_System.Migrations
{
    /// <inheritdoc />
    public partial class StaffMeg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "Id",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2025, 11, 24, 0, 31, 5, 665, DateTimeKind.Local).AddTicks(4957));

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "Id",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2025, 11, 24, 0, 31, 5, 668, DateTimeKind.Local).AddTicks(7765));

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "Id",
                keyValue: 3,
                column: "HireDate",
                value: new DateTime(2025, 11, 24, 0, 31, 5, 668, DateTimeKind.Local).AddTicks(7790));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "Id",
                keyValue: 1,
                column: "HireDate",
                value: new DateTime(2025, 11, 24, 0, 30, 48, 73, DateTimeKind.Local).AddTicks(1920));

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "Id",
                keyValue: 2,
                column: "HireDate",
                value: new DateTime(2025, 11, 24, 0, 30, 48, 76, DateTimeKind.Local).AddTicks(4950));

            migrationBuilder.UpdateData(
                table: "Staff",
                keyColumn: "Id",
                keyValue: 3,
                column: "HireDate",
                value: new DateTime(2025, 11, 24, 0, 30, 48, 76, DateTimeKind.Local).AddTicks(4974));
        }
    }
}
