using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddBugsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bugs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    ReportedBy = table.Column<int>(type: "int", nullable: false),
                    AssignedTo = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    SeverityId = table.Column<int>(type: "int", nullable: false),
                    PriorityId = table.Column<int>(type: "int", nullable: false),
                    ExpectedResult = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActualResult = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bugs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bugs_BugsSeverities_SeverityId",
                        column: x => x.SeverityId,
                        principalTable: "BugsSeverities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bugs_BugsStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "BugsStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bugs_Priorities_PriorityId",
                        column: x => x.PriorityId,
                        principalTable: "Priorities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bugs_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bugs_Users_AssignedTo",
                        column: x => x.AssignedTo,
                        principalTable: "Users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bugs_Users_ReportedBy",
                        column: x => x.ReportedBy,
                        principalTable: "Users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 45, 33, 334, DateTimeKind.Utc).AddTicks(8983));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 45, 33, 334, DateTimeKind.Utc).AddTicks(8985));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 45, 33, 334, DateTimeKind.Utc).AddTicks(8986));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 45, 33, 334, DateTimeKind.Utc).AddTicks(8987));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 45, 33, 334, DateTimeKind.Utc).AddTicks(9030));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 45, 33, 334, DateTimeKind.Utc).AddTicks(9032));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 45, 33, 334, DateTimeKind.Utc).AddTicks(9033));

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_AssignedTo",
                table: "Bugs",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_PriorityId",
                table: "Bugs",
                column: "PriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_ReportedBy",
                table: "Bugs",
                column: "ReportedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_SeverityId",
                table: "Bugs",
                column: "SeverityId");

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_StatusId",
                table: "Bugs",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_TaskId",
                table: "Bugs",
                column: "TaskId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bugs");

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 3, 51, 220, DateTimeKind.Utc).AddTicks(7826));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 3, 51, 220, DateTimeKind.Utc).AddTicks(7830));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 3, 51, 220, DateTimeKind.Utc).AddTicks(7831));

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 3, 51, 220, DateTimeKind.Utc).AddTicks(7832));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 3, 51, 220, DateTimeKind.Utc).AddTicks(7920));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 3, 51, 220, DateTimeKind.Utc).AddTicks(7921));

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 8, 18, 19, 3, 51, 220, DateTimeKind.Utc).AddTicks(7922));
        }
    }
}
