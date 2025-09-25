using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Demo.Migrations
{
    /// <inheritdoc />
    public partial class initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    DeptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Deptname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfcreation = table.Column<DateOnly>(type: "date", nullable: false),
                    Serial = table.Column<int>(type: "int", nullable: false),
                    Managefk = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.DeptId);
                });

            migrationBuilder.CreateTable(
                name: "empolyees",
                columns: table => new
                {
                    EmpID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Empname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    phonenumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    foreignkey = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empolyees", x => x.EmpID);
                    table.ForeignKey(
                        name: "FK_empolyees_Department_foreignkey",
                        column: x => x.foreignkey,
                        principalTable: "Department",
                        principalColumn: "DeptId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Department",
                columns: new[] { "DeptId", "DateOfcreation", "Deptname", "Managefk", "Serial" },
                values: new object[,]
                {
                    { 10, new DateOnly(2024, 11, 1), "design", null, 0 },
                    { 11, new DateOnly(2024, 2, 10), "software ", null, 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Department_Managefk",
                table: "Department",
                column: "Managefk",
                unique: true,
                filter: "[Managefk] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_empolyees_foreignkey",
                table: "empolyees",
                column: "foreignkey");

            migrationBuilder.AddForeignKey(
                name: "FK_Department_empolyees_Managefk",
                table: "Department",
                column: "Managefk",
                principalTable: "empolyees",
                principalColumn: "EmpID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Department_empolyees_Managefk",
                table: "Department");

            migrationBuilder.DropTable(
                name: "empolyees");

            migrationBuilder.DropTable(
                name: "Department");
        }
    }
}
