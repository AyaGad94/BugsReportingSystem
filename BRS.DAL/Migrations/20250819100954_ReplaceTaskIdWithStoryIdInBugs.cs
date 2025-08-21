using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceTaskIdWithStoryIdInBugs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bugs_Tasks_TaskId",
                table: "Bugs");

            migrationBuilder.RenameColumn(
                name: "TaskId",
                table: "Bugs",
                newName: "StoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Bugs_TaskId",
                table: "Bugs",
                newName: "IX_Bugs_StoryId");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Bugs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 10, 9, 53, 234, DateTimeKind.Utc).AddTicks(2700));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 10, 9, 53, 234, DateTimeKind.Utc).AddTicks(2703));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 10, 9, 53, 234, DateTimeKind.Utc).AddTicks(2704));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 10, 9, 53, 234, DateTimeKind.Utc).AddTicks(2705));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 10, 9, 53, 234, DateTimeKind.Utc).AddTicks(2741));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 10, 9, 53, 234, DateTimeKind.Utc).AddTicks(2742));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 19, 10, 9, 53, 234, DateTimeKind.Utc).AddTicks(2743));

            migrationBuilder.AddForeignKey(
                name: "FK_Bugs_Stories_StoryId",
                table: "Bugs",
                column: "StoryId",
                principalTable: "Stories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bugs_Stories_StoryId",
                table: "Bugs");

            migrationBuilder.RenameColumn(
                name: "StoryId",
                table: "Bugs",
                newName: "TaskId");

            migrationBuilder.RenameIndex(
                name: "IX_Bugs_StoryId",
                table: "Bugs",
                newName: "IX_Bugs_TaskId");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Bugs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 21, 6, 52, 3, DateTimeKind.Utc).AddTicks(6853));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 21, 6, 52, 3, DateTimeKind.Utc).AddTicks(6855));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 21, 6, 52, 3, DateTimeKind.Utc).AddTicks(6857));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 21, 6, 52, 3, DateTimeKind.Utc).AddTicks(6858));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 21, 6, 52, 3, DateTimeKind.Utc).AddTicks(6895));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 21, 6, 52, 3, DateTimeKind.Utc).AddTicks(6896));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 21, 6, 52, 3, DateTimeKind.Utc).AddTicks(6897));

            migrationBuilder.AddForeignKey(
                name: "FK_Bugs_Tasks_TaskId",
                table: "Bugs",
                column: "TaskId",
                principalTable: "Tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
