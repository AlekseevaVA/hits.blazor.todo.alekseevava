using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoServerApp.Migrations
{
    /// <inheritdoc />
    public partial class add_taskitem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Taskitems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinishDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taskitems", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Taskitems",
                columns: new[] { "Id", "CreatedDate", "Description", "FinishDate", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 11, 14, 51, 5, 970, DateTimeKind.Local).AddTicks(8021), "Описание задачи 1", null, "Задача 1" },
                    { 2, new DateTime(2026, 12, 11, 14, 51, 5, 970, DateTimeKind.Local).AddTicks(8035), "Описание задачи 2", null, "Задача 2" },
                    { 3, new DateTime(2026, 12, 11, 14, 51, 5, 970, DateTimeKind.Local).AddTicks(8037), "Описание задачи 3", null, "Задача 3" },
                    { 4, new DateTime(2026, 12, 11, 14, 51, 5, 970, DateTimeKind.Local).AddTicks(8038), "Описание задачи 4", null, "Задача 4" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Taskitems");
        }
    }
}
