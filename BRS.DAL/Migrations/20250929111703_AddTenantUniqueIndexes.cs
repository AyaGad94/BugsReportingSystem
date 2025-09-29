using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 11, 17, 2, 258, DateTimeKind.Utc).AddTicks(2311));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 11, 17, 2, 258, DateTimeKind.Utc).AddTicks(2315));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 11, 17, 2, 258, DateTimeKind.Utc).AddTicks(2316));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 11, 17, 2, 258, DateTimeKind.Utc).AddTicks(2317));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 11, 17, 2, 258, DateTimeKind.Utc).AddTicks(2372));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 11, 17, 2, 258, DateTimeKind.Utc).AddTicks(2374));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 11, 17, 2, 258, DateTimeKind.Utc).AddTicks(2375));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 10, 49, 52, 55, DateTimeKind.Utc).AddTicks(5035));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 10, 49, 52, 55, DateTimeKind.Utc).AddTicks(5042));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 10, 49, 52, 55, DateTimeKind.Utc).AddTicks(5043));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 10, 49, 52, 55, DateTimeKind.Utc).AddTicks(5044));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 10, 49, 52, 55, DateTimeKind.Utc).AddTicks(5122));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 10, 49, 52, 55, DateTimeKind.Utc).AddTicks(5123));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 29, 10, 49, 52, 55, DateTimeKind.Utc).AddTicks(5124));
        }
    }
}
