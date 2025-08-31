using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixBugHistoryUserFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BugHistories_Users_ChangedBy",
                table: "BugHistories");

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "BugHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "BugHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ChangedBy",
                table: "BugHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 28, 20, 49, 4, 398, DateTimeKind.Utc).AddTicks(8327));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 28, 20, 49, 4, 398, DateTimeKind.Utc).AddTicks(8330));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 28, 20, 49, 4, 398, DateTimeKind.Utc).AddTicks(8331));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 28, 20, 49, 4, 398, DateTimeKind.Utc).AddTicks(8332));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 28, 20, 49, 4, 398, DateTimeKind.Utc).AddTicks(8366));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 28, 20, 49, 4, 398, DateTimeKind.Utc).AddTicks(8367));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 28, 20, 49, 4, 398, DateTimeKind.Utc).AddTicks(8368));

            migrationBuilder.CreateIndex(
                name: "IX_BugHistories_CreatedBy",
                table: "BugHistories",
                column: "CreatedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_BugHistories_Users_ChangedBy",
                table: "BugHistories",
                column: "ChangedBy",
                principalTable: "Users",
                principalColumn: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_BugHistories_Users_CreatedBy",
                table: "BugHistories",
                column: "CreatedBy",
                principalTable: "Users",
                principalColumn: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BugHistories_Users_ChangedBy",
                table: "BugHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_BugHistories_Users_CreatedBy",
                table: "BugHistories");

            migrationBuilder.DropIndex(
                name: "IX_BugHistories_CreatedBy",
                table: "BugHistories");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "BugHistories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "BugHistories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ChangedBy",
                table: "BugHistories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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
                name: "FK_BugHistories_Users_ChangedBy",
                table: "BugHistories",
                column: "ChangedBy",
                principalTable: "Users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
