using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class TaskStoryRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Stories_StoryId",
                table: "Tasks");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Stories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Stories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Stories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Stories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8664));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8667));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8669));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8670));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8726));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8728));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8730));

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Stories_StoryId",
                table: "Tasks",
                column: "StoryId",
                principalTable: "Stories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Stories_StoryId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Stories");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Stories");

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 21, 10, 11, 854, DateTimeKind.Utc).AddTicks(9518));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 21, 10, 11, 854, DateTimeKind.Utc).AddTicks(9520));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 21, 10, 11, 854, DateTimeKind.Utc).AddTicks(9521));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 21, 10, 11, 854, DateTimeKind.Utc).AddTicks(9522));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 21, 10, 11, 854, DateTimeKind.Utc).AddTicks(9556));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 21, 10, 11, 854, DateTimeKind.Utc).AddTicks(9557));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 27, 21, 10, 11, 854, DateTimeKind.Utc).AddTicks(9568));

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Stories_StoryId",
                table: "Tasks",
                column: "StoryId",
                principalTable: "Stories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
