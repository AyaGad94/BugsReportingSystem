using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCreatedByToUserReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // First, convert existing string values to appropriate user IDs
            migrationBuilder.Sql(@"
                -- Map 'system' to admin user ID 1, convert valid numeric strings, set others to NULL
                UPDATE Users SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE Users SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE Tasks SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE Tasks SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE TaskHistories SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE TaskHistories SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE Stories SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE Stories SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE Roles SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE Roles SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE ProjectStatuses SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE ProjectStatuses SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE Projects SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE Projects SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE ProjectMembers SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE ProjectMembers SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE Priorities SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE Priorities SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE BugsStatuses SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE BugsStatuses SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE BugsSeverities SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE BugsSeverities SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE Bugs SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE Bugs SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE BugCommentVotes SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE BugCommentVotes SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE BugComments SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE BugComments SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
                
                UPDATE BugAttachments SET CreatedBy = CASE 
                    WHEN CreatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(CreatedBy) = 1 AND TRY_CAST(CreatedBy AS INT) IS NOT NULL THEN TRY_CAST(CreatedBy AS INT)
                    ELSE NULL 
                END WHERE CreatedBy IS NOT NULL;
                
                UPDATE BugAttachments SET UpdatedBy = CASE 
                    WHEN UpdatedBy = 'system' THEN 1 
                    WHEN ISNUMERIC(UpdatedBy) = 1 AND TRY_CAST(UpdatedBy AS INT) IS NOT NULL THEN TRY_CAST(UpdatedBy AS INT)
                    ELSE NULL 
                END WHERE UpdatedBy IS NOT NULL;
            ");
            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "Users",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "Users",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "Tasks",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "Tasks",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "TaskHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "TaskHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "Stories",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "Stories",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "Roles",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "Roles",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "ProjectStatuses",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "ProjectStatuses",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "Projects",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "Projects",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "ProjectMembers",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "ProjectMembers",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "Priorities",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "Priorities",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "BugsStatuses",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "BugsStatuses",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "BugsSeverities",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "BugsSeverities",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "Bugs",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "Bugs",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "BugCommentVotes",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "BugCommentVotes",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "BugComments",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "BugComments",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UpdatedBy",
                table: "BugAttachments",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CreatedBy",
                table: "BugAttachments",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 18, 55, 38, 345, DateTimeKind.Utc).AddTicks(4094), null, null });

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 18, 55, 38, 345, DateTimeKind.Utc).AddTicks(4095), null, null });

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 18, 55, 38, 345, DateTimeKind.Utc).AddTicks(4096), null, null });

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 18, 55, 38, 345, DateTimeKind.Utc).AddTicks(4097), null, null });

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 18, 55, 38, 345, DateTimeKind.Utc).AddTicks(4125), null, null });

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 18, 55, 38, 345, DateTimeKind.Utc).AddTicks(4126), null, null });

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 18, 55, 38, 345, DateTimeKind.Utc).AddTicks(4127), null, null });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 4,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Projects_CreatedBy",
                table: "Projects",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_UpdatedBy",
                table: "Projects",
                column: "UpdatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BugComments_CreatedBy",
                table: "BugComments",
                column: "CreatedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_BugComments_Users_CreatedBy",
                table: "BugComments",
                column: "CreatedBy",
                principalTable: "Users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Users_CreatedBy",
                table: "Projects",
                column: "CreatedBy",
                principalTable: "Users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Users_UpdatedBy",
                table: "Projects",
                column: "UpdatedBy",
                principalTable: "Users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BugComments_Users_CreatedBy",
                table: "BugComments");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Users_CreatedBy",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Projects_Users_UpdatedBy",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_CreatedBy",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_Projects_UpdatedBy",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_BugComments_CreatedBy",
                table: "BugComments");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Tasks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Tasks",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "TaskHistories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "TaskHistories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Stories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Stories",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ProjectStatuses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ProjectStatuses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "ProjectMembers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "ProjectMembers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Priorities",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Priorities",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "BugsStatuses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "BugsStatuses",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "BugsSeverities",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "BugsSeverities",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "Bugs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "Bugs",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "BugCommentVotes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "BugCommentVotes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "BugComments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "BugComments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedBy",
                table: "BugAttachments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CreatedBy",
                table: "BugAttachments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8664), null, null });

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8667), null, null });

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8669), null, null });

            migrationBuilder.UpdateData(
                table: "BugsSeverities",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8670), null, null });

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8726), null, null });

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8728), null, null });

            migrationBuilder.UpdateData(
                table: "BugsStatuses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "CreatedBy", "UpdatedBy" },
                values: new object[] { new DateTime(2025, 9, 1, 14, 58, 43, 341, DateTimeKind.Utc).AddTicks(8730), null, null });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "ProjectStatuses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "user_id",
                keyValue: 4,
                columns: new[] { "CreatedBy", "UpdatedBy" },
                values: new object[] { null, null });
        }
    }
}
