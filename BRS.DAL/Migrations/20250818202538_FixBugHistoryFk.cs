using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixBugHistoryFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BugHistories_Users_UserId",
                table: "BugHistories");

            migrationBuilder.DropIndex(
                name: "IX_BugHistories_UserId",
                table: "BugHistories");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "BugHistories");

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 25, 38, 389, DateTimeKind.Utc).AddTicks(9408));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 25, 38, 389, DateTimeKind.Utc).AddTicks(9411));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 25, 38, 389, DateTimeKind.Utc).AddTicks(9413));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 25, 38, 389, DateTimeKind.Utc).AddTicks(9414));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 25, 38, 389, DateTimeKind.Utc).AddTicks(9450));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 25, 38, 389, DateTimeKind.Utc).AddTicks(9451));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 25, 38, 389, DateTimeKind.Utc).AddTicks(9452));

            migrationBuilder.CreateIndex(
                name: "IX_BugHistories_ChangedBy",
                table: "BugHistories",
                column: "ChangedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_BugHistories_Users_ChangedBy",
                table: "BugHistories",
                column: "ChangedBy",
                principalTable: "Users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BugHistories_Users_ChangedBy",
                table: "BugHistories");

            migrationBuilder.DropIndex(
                name: "IX_BugHistories_ChangedBy",
                table: "BugHistories");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "BugHistories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 9, 5, 59, DateTimeKind.Utc).AddTicks(4110));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 9, 5, 59, DateTimeKind.Utc).AddTicks(4113));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 9, 5, 59, DateTimeKind.Utc).AddTicks(4114));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 9, 5, 59, DateTimeKind.Utc).AddTicks(4115));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 9, 5, 59, DateTimeKind.Utc).AddTicks(4149));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 9, 5, 59, DateTimeKind.Utc).AddTicks(4151));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 20, 9, 5, 59, DateTimeKind.Utc).AddTicks(4152));

            migrationBuilder.CreateIndex(
                name: "IX_BugHistories_UserId",
                table: "BugHistories",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_BugHistories_Users_UserId",
                table: "BugHistories",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
