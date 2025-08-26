using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTokenVersionToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TokenVersion",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 7, 28, 40, 343, DateTimeKind.Utc).AddTicks(7339));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 7, 28, 40, 343, DateTimeKind.Utc).AddTicks(7341));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 7, 28, 40, 343, DateTimeKind.Utc).AddTicks(7342));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 7, 28, 40, 343, DateTimeKind.Utc).AddTicks(7342));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 7, 28, 40, 343, DateTimeKind.Utc).AddTicks(7372));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 7, 28, 40, 343, DateTimeKind.Utc).AddTicks(7373));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 7, 28, 40, 343, DateTimeKind.Utc).AddTicks(7374));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenVersion",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 22, 22, 19, 38, 460, DateTimeKind.Utc).AddTicks(6259));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 22, 22, 19, 38, 460, DateTimeKind.Utc).AddTicks(6262));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 22, 22, 19, 38, 460, DateTimeKind.Utc).AddTicks(6263));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 22, 22, 19, 38, 460, DateTimeKind.Utc).AddTicks(6264));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 22, 22, 19, 38, 460, DateTimeKind.Utc).AddTicks(6357));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 22, 22, 19, 38, 460, DateTimeKind.Utc).AddTicks(6358));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 22, 22, 19, 38, 460, DateTimeKind.Utc).AddTicks(6359));
        }
    }
}
