using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminUserSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "user_id", "created_at", "CreatedBy", "email", "fname", "is_deleted", "lname", "password", "ProfilePicturePath", "role_id", "UpdatedBy", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin1@gmail.com", "Admin", false, "Admin1", "O04maomAXJ0CD5rKZjitY+hwH8jHXAyhlS0UBU0fEM8=!", null, 1, null, "Admin 1" },
                    { 2, new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin2@gmail.com", "Admin", false, "Admin2", "O04maomAXJ0CD5rKZjitY+hwH8jHXAyhlS0UBU0fEM8=", null, 1, null, "Admin 2" },
                    { 3, new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin3@gmail.com", "Admin", false, "Admin3", "O04maomAXJ0CD5rKZjitY+hwH8jHXAyhlS0UBU0fEM8=", null, 1, null, "Admin 3" },
                    { 4, new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "admin4@gmail.com", "Admin", false, "Admin 4", "O04maomAXJ0CD5rKZjitY+hwH8jHXAyhlS0UBU0fEM8=", null, 1, null, "Frontend Admin" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 15, 26, 1, 439, DateTimeKind.Utc).AddTicks(3847));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 15, 26, 1, 439, DateTimeKind.Utc).AddTicks(3849));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 15, 26, 1, 439, DateTimeKind.Utc).AddTicks(3850));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 15, 26, 1, 439, DateTimeKind.Utc).AddTicks(3851));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 15, 26, 1, 439, DateTimeKind.Utc).AddTicks(3886));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 15, 26, 1, 439, DateTimeKind.Utc).AddTicks(3888));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 25, 15, 26, 1, 439, DateTimeKind.Utc).AddTicks(3888));
        }
    }
}
