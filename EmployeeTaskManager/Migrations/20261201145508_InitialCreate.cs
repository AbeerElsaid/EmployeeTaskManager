using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeTaskManager.Migrations;

/// <inheritdoc />
public partial class _20261201145508_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Employees",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Department = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Employees", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "EmployeeTasks",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Deadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                PdfFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                EmployeeId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmployeeTasks", x => x.Id);
                table.ForeignKey(
                    name: "FK_EmployeeTasks_Employees_EmployeeId",
                    column: x => x.EmployeeId,
                    principalTable: "Employees",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Employees",
            columns: new[] { "Id", "Department", "Name" },
            values: new object[,]
            {
                { 1, "Backend", "Ahmed Mahmoud" },
                { 2, "Frontend", "Sara Khaled" },
                { 3, "UI/UX", "Omar Tarek" },
                { 4, "Testing", "Nourhan Ali" },
                { 5, "DevOps", "Youssef Adel" },
                { 6, "Mobile", "Mariam Hassan" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_EmployeeTasks_EmployeeId",
            table: "EmployeeTasks",
            column: "EmployeeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EmployeeTasks");

        migrationBuilder.DropTable(
            name: "Employees");
    }
}
