using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddBugsSeverityTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BugsSeverities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BugsSeverities", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BugsSeverities",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Name", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 18, 18, 57, 30, 350, DateTimeKind.Utc).AddTicks(1127), null, "Critical", null, null },
                    { 2, new DateTime(2025, 8, 18, 18, 57, 30, 350, DateTimeKind.Utc).AddTicks(1129), null, "High", null, null },
                    { 3, new DateTime(2025, 8, 18, 18, 57, 30, 350, DateTimeKind.Utc).AddTicks(1131), null, "Medium", null, null },
                    { 4, new DateTime(2025, 8, 18, 18, 57, 30, 350, DateTimeKind.Utc).AddTicks(1132), null, "Low", null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BugsSeverities");
        }
    }
}
