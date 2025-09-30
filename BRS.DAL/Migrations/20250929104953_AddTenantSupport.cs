using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BRS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Create Tenants table
            migrationBuilder.CreateTable(
                name: "Tenants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SubscriptionStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenants", x => x.Id);
                });

            // 2. Insert Default Tenant
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM Tenants WHERE Name = 'Default Tenant')
                BEGIN
                    INSERT INTO Tenants (Name, SubscriptionStatus, CreatedAt)
                    VALUES ('Default Tenant', 'Active', GETUTCDATE())
                END
            ");

            // 3. Add TenantId column to all main tables
            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Tasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Projects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "Bugs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TenantId",
                table: "BugComments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // 4. Assign existing records to Default Tenant
            migrationBuilder.Sql(@"
                DECLARE @DefaultTenantId INT = (SELECT TOP 1 Id FROM Tenants WHERE Name = 'Default Tenant');

                UPDATE Users SET TenantId = @DefaultTenantId WHERE TenantId = 0;
                UPDATE Tasks SET TenantId = @DefaultTenantId WHERE TenantId = 0;
                UPDATE Projects SET TenantId = @DefaultTenantId WHERE TenantId = 0;
                UPDATE Bugs SET TenantId = @DefaultTenantId WHERE TenantId = 0;
                UPDATE BugComments SET TenantId = @DefaultTenantId WHERE TenantId = 0;
            ");

            // 5. Create Indexes
            migrationBuilder.CreateIndex(
                name: "IX_Users_TenantId",
                table: "Users",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_TenantId",
                table: "Tasks",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_TenantId",
                table: "Projects",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_TenantId",
                table: "Bugs",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_BugComments_TenantId",
                table: "BugComments",
                column: "TenantId");

            // 6. Add Foreign Keys
            migrationBuilder.AddForeignKey(
                name: "FK_Users_Tenants_TenantId",
                table: "Users",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Tenants_TenantId",
                table: "Tasks",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Projects_Tenants_TenantId",
                table: "Projects",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bugs_Tenants_TenantId",
                table: "Bugs",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BugComments_Tenants_TenantId",
                table: "BugComments",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Users_Tenants_TenantId", table: "Users");
            migrationBuilder.DropForeignKey(name: "FK_Tasks_Tenants_TenantId", table: "Tasks");
            migrationBuilder.DropForeignKey(name: "FK_Projects_Tenants_TenantId", table: "Projects");
            migrationBuilder.DropForeignKey(name: "FK_Bugs_Tenants_TenantId", table: "Bugs");
            migrationBuilder.DropForeignKey(name: "FK_BugComments_Tenants_TenantId", table: "BugComments");

            migrationBuilder.DropIndex(name: "IX_Users_TenantId", table: "Users");
            migrationBuilder.DropIndex(name: "IX_Tasks_TenantId", table: "Tasks");
            migrationBuilder.DropIndex(name: "IX_Projects_TenantId", table: "Projects");
            migrationBuilder.DropIndex(name: "IX_Bugs_TenantId", table: "Bugs");
            migrationBuilder.DropIndex(name: "IX_BugComments_TenantId", table: "BugComments");

            migrationBuilder.DropColumn(name: "TenantId", table: "Users");
            migrationBuilder.DropColumn(name: "TenantId", table: "Tasks");
            migrationBuilder.DropColumn(name: "TenantId", table: "Projects");
            migrationBuilder.DropColumn(name: "TenantId", table: "Bugs");
            migrationBuilder.DropColumn(name: "TenantId", table: "BugComments");

            migrationBuilder.DropTable(name: "Tenants");
        }
    }
}
