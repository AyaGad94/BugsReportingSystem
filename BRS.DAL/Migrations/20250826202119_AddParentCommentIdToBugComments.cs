using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddParentCommentIdToBugComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentCommentId",
                table: "BugComments",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 20, 21, 19, 118, DateTimeKind.Utc).AddTicks(4789));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 20, 21, 19, 118, DateTimeKind.Utc).AddTicks(4792));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 20, 21, 19, 118, DateTimeKind.Utc).AddTicks(4793));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 20, 21, 19, 118, DateTimeKind.Utc).AddTicks(4794));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 20, 21, 19, 118, DateTimeKind.Utc).AddTicks(4831));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 20, 21, 19, 118, DateTimeKind.Utc).AddTicks(4832));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 26, 20, 21, 19, 118, DateTimeKind.Utc).AddTicks(4832));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 1,
                column: "TokenVersion",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 2,
                column: "TokenVersion",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 3,
                column: "TokenVersion",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 4,
                column: "TokenVersion",
                value: 1);

            migrationBuilder.CreateIndex(
                name: "IX_BugComments_ParentCommentId",
                table: "BugComments",
                column: "ParentCommentId");

            migrationBuilder.AddForeignKey(
                name: "FK_BugComments_BugComments_ParentCommentId",
                table: "BugComments",
                column: "ParentCommentId",
                principalTable: "BugComments",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BugComments_BugComments_ParentCommentId",
                table: "BugComments");

            migrationBuilder.DropIndex(
                name: "IX_BugComments_ParentCommentId",
                table: "BugComments");

            migrationBuilder.DropColumn(
                name: "ParentCommentId",
                table: "BugComments");

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 16, 56, 51, 533, DateTimeKind.Utc).AddTicks(5582));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 16, 56, 51, 533, DateTimeKind.Utc).AddTicks(5585));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 16, 56, 51, 533, DateTimeKind.Utc).AddTicks(5586));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 16, 56, 51, 533, DateTimeKind.Utc).AddTicks(5586));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 16, 56, 51, 533, DateTimeKind.Utc).AddTicks(5623));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 16, 56, 51, 533, DateTimeKind.Utc).AddTicks(5624));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 16, 56, 51, 533, DateTimeKind.Utc).AddTicks(5624));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 1,
                column: "TokenVersion",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 2,
                column: "TokenVersion",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 3,
                column: "TokenVersion",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 4,
                column: "TokenVersion",
                value: 0);
        }
    }
}
