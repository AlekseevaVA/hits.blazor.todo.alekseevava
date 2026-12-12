using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TodoServerApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedFullGroupsAndWorks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Comment", "Date", "Score" },
                values: new object[] { "Лаб. 1", new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15 });

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Comment", "CourseId", "Date", "Score", "StudentId" },
                values: new object[] { "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 2 });

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Comment", "Date", "Score", "StudentId" },
                values: new object[] { "Лаб. 1", new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 3 });

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Comment", "CourseId", "Date", "Score", "StudentId" },
                values: new object[] { "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 4 });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Id", "Comment", "CourseId", "Date", "Score", "StudentId" },
                values: new object[,]
                {
                    { 46, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 1 },
                    { 47, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 2 },
                    { 48, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 3 },
                    { 49, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 4 },
                    { 91, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 1 },
                    { 92, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 2 },
                    { 93, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 3 },
                    { 94, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 4 },
                    { 136, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 1 },
                    { 137, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 2 },
                    { 138, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 3 },
                    { 139, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 4 },
                    { 181, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 1 },
                    { 182, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 2 },
                    { 183, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 3 },
                    { 184, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 4 },
                    { 226, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 1 },
                    { 227, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 2 },
                    { 228, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 3 },
                    { 229, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 4 },
                    { 271, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 1 },
                    { 272, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 2 },
                    { 273, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 3 },
                    { 274, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 4 },
                    { 316, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 1 },
                    { 317, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 2 },
                    { 318, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 3 },
                    { 319, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 4 },
                    { 361, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 1 },
                    { 362, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 2 },
                    { 363, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 3 },
                    { 364, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 4 },
                    { 406, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 1 },
                    { 407, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 2 },
                    { 408, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 3 },
                    { 409, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 4 },
                    { 451, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 1 },
                    { 452, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 2 },
                    { 453, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 3 },
                    { 454, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 4 },
                    { 496, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 1 },
                    { 497, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 2 },
                    { 498, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 3 },
                    { 499, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 4 }
                });

            migrationBuilder.InsertData(
                table: "Groups",
                columns: new[] { "Id", "Name" },
                values: new object[] { 3, "ИТ-23" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "FullName",
                value: "Белов Артем");

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FullName", "GroupId" },
                values: new object[] { "Васильева Дарья", 1 });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FullName", "GroupId" },
                values: new object[] { "Громов Максим", 1 });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "FullName", "GroupId" },
                values: new object[,]
                {
                    { 5, "Давыдова Алиса", 1 },
                    { 6, "Егоров Никита", 1 },
                    { 7, "Жукова Полина", 1 },
                    { 8, "Зайцев Кирилл", 1 },
                    { 9, "Иванов Иван", 1 },
                    { 10, "Козлова Софья", 1 },
                    { 11, "Лебедев Дмитрий", 1 },
                    { 12, "Морозова Виктория", 1 },
                    { 13, "Новиков Егор", 1 },
                    { 14, "Орлова Мария", 1 },
                    { 15, "Павлов Александр", 1 },
                    { 16, "Абрамова Ксения", 2 },
                    { 17, "Борисов Илья", 2 },
                    { 18, "Волкова Екатерина", 2 },
                    { 19, "Голубев Роман", 2 },
                    { 20, "Денисова Анна", 2 },
                    { 21, "Ершов Тимофей", 2 },
                    { 22, "Захарова Валерия", 2 },
                    { 23, "Ильин Андрей", 2 },
                    { 24, "Карпова Елизавета", 2 },
                    { 25, "Логинов Михаил", 2 },
                    { 26, "Макарова Алина", 2 },
                    { 27, "Николаев Денис", 2 },
                    { 28, "Осипова Вероника", 2 },
                    { 29, "Петров Пётр", 2 },
                    { 30, "Романова Юлия", 2 }
                });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Id", "Comment", "CourseId", "Date", "Score", "StudentId" },
                values: new object[,]
                {
                    { 5, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 5 },
                    { 6, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 6 },
                    { 7, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 7 },
                    { 8, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 8 },
                    { 9, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 9 },
                    { 10, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 10 },
                    { 11, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 11 },
                    { 12, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 12 },
                    { 13, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 13 },
                    { 14, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 14 },
                    { 15, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 15 },
                    { 16, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 16 },
                    { 17, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 17 },
                    { 18, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 18 },
                    { 19, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 19 },
                    { 20, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 20 },
                    { 21, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 21 },
                    { 22, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 22 },
                    { 23, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 23 },
                    { 24, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 24 },
                    { 25, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 25 },
                    { 26, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 26 },
                    { 27, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 27 },
                    { 28, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 28 },
                    { 29, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 29 },
                    { 30, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 30 },
                    { 50, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 5 },
                    { 51, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 6 },
                    { 52, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 7 },
                    { 53, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 8 },
                    { 54, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 9 },
                    { 55, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 10 },
                    { 56, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 11 },
                    { 57, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 12 },
                    { 58, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 13 },
                    { 59, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 14 },
                    { 60, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 15 },
                    { 61, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 16 },
                    { 62, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 17 },
                    { 63, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 18 },
                    { 64, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 19 },
                    { 65, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 20 },
                    { 66, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 21 },
                    { 67, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 22 },
                    { 68, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 23 },
                    { 69, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 24 },
                    { 70, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 25 },
                    { 71, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 26 },
                    { 72, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 27 },
                    { 73, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 28 },
                    { 74, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 29 },
                    { 75, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 30 },
                    { 95, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 5 },
                    { 96, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 6 },
                    { 97, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 7 },
                    { 98, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 8 },
                    { 99, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 9 },
                    { 100, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 10 },
                    { 101, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 11 },
                    { 102, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 12 },
                    { 103, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 13 },
                    { 104, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 14 },
                    { 105, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 15 },
                    { 106, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 16 },
                    { 107, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 17 },
                    { 108, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 18 },
                    { 109, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 19 },
                    { 110, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 20 },
                    { 111, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 21 },
                    { 112, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 22 },
                    { 113, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 23 },
                    { 114, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 24 },
                    { 115, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 25 },
                    { 116, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 26 },
                    { 117, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 27 },
                    { 118, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 28 },
                    { 119, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 29 },
                    { 120, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 30 },
                    { 140, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 5 },
                    { 141, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 6 },
                    { 142, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 7 },
                    { 143, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 8 },
                    { 144, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 9 },
                    { 145, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 10 },
                    { 146, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 11 },
                    { 147, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 12 },
                    { 148, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 13 },
                    { 149, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 14 },
                    { 150, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 15 },
                    { 151, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 16 },
                    { 152, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 17 },
                    { 153, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 18 },
                    { 154, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 19 },
                    { 155, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 20 },
                    { 156, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 21 },
                    { 157, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 22 },
                    { 158, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 23 },
                    { 159, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 24 },
                    { 160, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 25 },
                    { 161, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 26 },
                    { 162, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 27 },
                    { 163, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 28 },
                    { 164, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 29 },
                    { 165, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 30 },
                    { 185, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 5 },
                    { 186, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 6 },
                    { 187, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 7 },
                    { 188, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 8 },
                    { 189, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 9 },
                    { 190, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 10 },
                    { 191, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 11 },
                    { 192, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 12 },
                    { 193, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 13 },
                    { 194, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 14 },
                    { 195, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 15 },
                    { 196, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 16 },
                    { 197, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 17 },
                    { 198, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 18 },
                    { 199, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 19 },
                    { 200, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 20 },
                    { 201, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 21 },
                    { 202, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 22 },
                    { 203, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 23 },
                    { 204, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 24 },
                    { 205, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 25 },
                    { 206, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 26 },
                    { 207, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 27 },
                    { 208, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 28 },
                    { 209, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 29 },
                    { 210, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 30 },
                    { 230, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 5 },
                    { 231, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 6 },
                    { 232, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 7 },
                    { 233, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 8 },
                    { 234, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 9 },
                    { 235, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 10 },
                    { 236, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 11 },
                    { 237, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 12 },
                    { 238, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 13 },
                    { 239, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 14 },
                    { 240, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 15 },
                    { 241, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 16 },
                    { 242, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 17 },
                    { 243, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 18 },
                    { 244, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 19 },
                    { 245, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 20 },
                    { 246, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 21 },
                    { 247, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 22 },
                    { 248, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 23 },
                    { 249, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 24 },
                    { 250, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 25 },
                    { 251, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 26 },
                    { 252, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 27 },
                    { 253, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 28 },
                    { 254, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 29 },
                    { 255, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 30 },
                    { 275, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 5 },
                    { 276, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 6 },
                    { 277, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 7 },
                    { 278, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 8 },
                    { 279, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 9 },
                    { 280, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 10 },
                    { 281, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 11 },
                    { 282, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 12 },
                    { 283, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 13 },
                    { 284, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 14 },
                    { 285, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 15 },
                    { 286, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 16 },
                    { 287, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 17 },
                    { 288, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 18 },
                    { 289, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 19 },
                    { 290, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 20 },
                    { 291, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 21 },
                    { 292, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 22 },
                    { 293, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 23 },
                    { 294, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 24 },
                    { 295, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 25 },
                    { 296, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 26 },
                    { 297, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 27 },
                    { 298, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 28 },
                    { 299, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 29 },
                    { 300, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 30 },
                    { 320, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 5 },
                    { 321, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 6 },
                    { 322, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 7 },
                    { 323, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 8 },
                    { 324, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 9 },
                    { 325, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 10 },
                    { 326, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 11 },
                    { 327, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 12 },
                    { 328, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 13 },
                    { 329, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 14 },
                    { 330, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 15 },
                    { 331, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 16 },
                    { 332, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 17 },
                    { 333, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 18 },
                    { 334, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 19 },
                    { 335, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 20 },
                    { 336, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 21 },
                    { 337, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 22 },
                    { 338, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 23 },
                    { 339, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 24 },
                    { 340, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 25 },
                    { 341, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 26 },
                    { 342, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 27 },
                    { 343, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 28 },
                    { 344, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 29 },
                    { 345, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 30 },
                    { 365, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 5 },
                    { 366, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 6 },
                    { 367, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 7 },
                    { 368, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 8 },
                    { 369, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 9 },
                    { 370, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 10 },
                    { 371, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 11 },
                    { 372, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 12 },
                    { 373, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 13 },
                    { 374, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 14 },
                    { 375, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 15 },
                    { 376, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 16 },
                    { 377, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 17 },
                    { 378, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 18 },
                    { 379, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 19 },
                    { 380, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 20 },
                    { 381, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 21 },
                    { 382, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 22 },
                    { 383, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 23 },
                    { 384, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 24 },
                    { 385, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 25 },
                    { 386, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 26 },
                    { 387, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 27 },
                    { 388, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 28 },
                    { 389, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 29 },
                    { 390, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 30 },
                    { 410, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 5 },
                    { 411, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 6 },
                    { 412, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 7 },
                    { 413, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 8 },
                    { 414, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 9 },
                    { 415, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 10 },
                    { 416, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 11 },
                    { 417, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 12 },
                    { 418, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 13 },
                    { 419, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 14 },
                    { 420, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 15 },
                    { 421, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 16 },
                    { 422, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 17 },
                    { 423, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 18 },
                    { 424, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 19 },
                    { 425, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 20 },
                    { 426, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 21 },
                    { 427, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 22 },
                    { 428, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 23 },
                    { 429, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 24 },
                    { 430, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 25 },
                    { 431, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 26 },
                    { 432, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 27 },
                    { 433, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 28 },
                    { 434, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 29 },
                    { 435, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 30 },
                    { 455, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 5 },
                    { 456, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 6 },
                    { 457, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 7 },
                    { 458, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 8 },
                    { 459, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 9 },
                    { 460, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 10 },
                    { 461, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 11 },
                    { 462, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 12 },
                    { 463, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 13 },
                    { 464, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 14 },
                    { 465, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 15 },
                    { 466, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 16 },
                    { 467, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 17 },
                    { 468, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 18 },
                    { 469, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 19 },
                    { 470, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 20 },
                    { 471, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 21 },
                    { 472, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 22 },
                    { 473, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 23 },
                    { 474, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 24 },
                    { 475, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 25 },
                    { 476, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 26 },
                    { 477, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 27 },
                    { 478, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 28 },
                    { 479, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 29 },
                    { 480, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 30 },
                    { 500, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 5 },
                    { 501, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 6 },
                    { 502, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 7 },
                    { 503, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 8 },
                    { 504, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 9 },
                    { 505, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 10 },
                    { 506, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 11 },
                    { 507, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 12 },
                    { 508, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 13 },
                    { 509, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 14 },
                    { 510, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 15 },
                    { 511, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 16 },
                    { 512, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 17 },
                    { 513, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 18 },
                    { 514, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 19 },
                    { 515, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 20 },
                    { 516, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 21 },
                    { 517, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 22 },
                    { 518, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 23 },
                    { 519, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 24 },
                    { 520, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 25 },
                    { 521, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 26 },
                    { 522, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 27 },
                    { 523, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 28 },
                    { 524, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 29 },
                    { 525, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 30 }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "FullName", "GroupId" },
                values: new object[,]
                {
                    { 31, "Андреев Сергей", 3 },
                    { 32, "Быкова Татьяна", 3 },
                    { 33, "Виноградов Павел", 3 },
                    { 34, "Григорьева Ольга", 3 },
                    { 35, "Дмитриев Алексей", 3 },
                    { 36, "Ефимова Наталья", 3 },
                    { 37, "Зуев Владимир", 3 },
                    { 38, "Исаева Анастасия", 3 },
                    { 39, "Калинин Степан", 3 },
                    { 40, "Лазарева Кристина", 3 },
                    { 41, "Мельников Константин", 3 },
                    { 42, "Нестерова Елена", 3 },
                    { 43, "Овчинников Владислав", 3 },
                    { 44, "Полякова Ирина", 3 },
                    { 45, "Соколов Глеб", 3 }
                });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Id", "Comment", "CourseId", "Date", "Score", "StudentId" },
                values: new object[,]
                {
                    { 31, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 31 },
                    { 32, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 32 },
                    { 33, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 33 },
                    { 34, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 34 },
                    { 35, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 35 },
                    { 36, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 36 },
                    { 37, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 37 },
                    { 38, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 38 },
                    { 39, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 39 },
                    { 40, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 40 },
                    { 41, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 41 },
                    { 42, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 42 },
                    { 43, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 43 },
                    { 44, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 44 },
                    { 45, "Лаб. 1", 1, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 45 },
                    { 76, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 31 },
                    { 77, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 32 },
                    { 78, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 33 },
                    { 79, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 34 },
                    { 80, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 35 },
                    { 81, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 36 },
                    { 82, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 37 },
                    { 83, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 38 },
                    { 84, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 39 },
                    { 85, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 40 },
                    { 86, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 41 },
                    { 87, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 42 },
                    { 88, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 43 },
                    { 89, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 44 },
                    { 90, "Лаб. 2", 1, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 45 },
                    { 121, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 31 },
                    { 122, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 32 },
                    { 123, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 33 },
                    { 124, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 34 },
                    { 125, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 35 },
                    { 126, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 36 },
                    { 127, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 37 },
                    { 128, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 38 },
                    { 129, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 39 },
                    { 130, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 40 },
                    { 131, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 41 },
                    { 132, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 42 },
                    { 133, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 43 },
                    { 134, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 44 },
                    { 135, "Лаб. 3", 1, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 45 },
                    { 166, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 31 },
                    { 167, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 32 },
                    { 168, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 33 },
                    { 169, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 34 },
                    { 170, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 35 },
                    { 171, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 36 },
                    { 172, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 37 },
                    { 173, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 38 },
                    { 174, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 39 },
                    { 175, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 40 },
                    { 176, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 41 },
                    { 177, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 42 },
                    { 178, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 43 },
                    { 179, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 44 },
                    { 180, "Тест", 1, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 45 },
                    { 211, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 31 },
                    { 212, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 32 },
                    { 213, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 33 },
                    { 214, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 34 },
                    { 215, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 35 },
                    { 216, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 36 },
                    { 217, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 37 },
                    { 218, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 38 },
                    { 219, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 39 },
                    { 220, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 40 },
                    { 221, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 41 },
                    { 222, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 42 },
                    { 223, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 43 },
                    { 224, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 44 },
                    { 225, "Лаб. 1", 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 45 },
                    { 256, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 31 },
                    { 257, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 32 },
                    { 258, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 33 },
                    { 259, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 34 },
                    { 260, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 35 },
                    { 261, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 36 },
                    { 262, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 37 },
                    { 263, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 38 },
                    { 264, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 39 },
                    { 265, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 40 },
                    { 266, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 41 },
                    { 267, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 42 },
                    { 268, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 43 },
                    { 269, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 44 },
                    { 270, "Лаб. 2", 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 45 },
                    { 301, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 31 },
                    { 302, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 32 },
                    { 303, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 33 },
                    { 304, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 34 },
                    { 305, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 35 },
                    { 306, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 36 },
                    { 307, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 37 },
                    { 308, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 38 },
                    { 309, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 39 },
                    { 310, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 40 },
                    { 311, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 41 },
                    { 312, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 42 },
                    { 313, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 43 },
                    { 314, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 44 },
                    { 315, "Практика", 2, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 45 },
                    { 346, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 31 },
                    { 347, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 32 },
                    { 348, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 33 },
                    { 349, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 34 },
                    { 350, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 35 },
                    { 351, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 36 },
                    { 352, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 37 },
                    { 353, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 38 },
                    { 354, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 39 },
                    { 355, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 40 },
                    { 356, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 41 },
                    { 357, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 42 },
                    { 358, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 43 },
                    { 359, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 44 },
                    { 360, "Зачёт", 2, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 45 },
                    { 391, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 31 },
                    { 392, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 32 },
                    { 393, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 33 },
                    { 394, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 34 },
                    { 395, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 35 },
                    { 396, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 36 },
                    { 397, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 37 },
                    { 398, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 38 },
                    { 399, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 39 },
                    { 400, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 40 },
                    { 401, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 41 },
                    { 402, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 42 },
                    { 403, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 43 },
                    { 404, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 44 },
                    { 405, "Лаб. 1", 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 45 },
                    { 436, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 31 },
                    { 437, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 32 },
                    { 438, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 33 },
                    { 439, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 34 },
                    { 440, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 35 },
                    { 441, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 36 },
                    { 442, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 37 },
                    { 443, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 38 },
                    { 444, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 39 },
                    { 445, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 40 },
                    { 446, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 41 },
                    { 447, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 42 },
                    { 448, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 43 },
                    { 449, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 44 },
                    { 450, "Лаб. 2", 3, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 45 },
                    { 481, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 31 },
                    { 482, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 32 },
                    { 483, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 33 },
                    { 484, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 34 },
                    { 485, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 35 },
                    { 486, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 36 },
                    { 487, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 37 },
                    { 488, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 38 },
                    { 489, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 39 },
                    { 490, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 40 },
                    { 491, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 41 },
                    { 492, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 42 },
                    { 493, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 43 },
                    { 494, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 44 },
                    { 495, "Макет", 3, new DateTime(2026, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 45 },
                    { 526, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 31 },
                    { 527, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 32 },
                    { 528, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 33 },
                    { 529, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 34 },
                    { 530, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 35 },
                    { 531, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 36 },
                    { 532, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 37 },
                    { 533, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 38 },
                    { 534, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 12, 39 },
                    { 535, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 40 },
                    { 536, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 41 },
                    { 537, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 13, 42 },
                    { 538, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 16, 43 },
                    { 539, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 44 },
                    { 540, "Проект", 3, new DateTime(2026, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 45 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 325);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 326);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 327);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 328);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 329);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 330);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 335);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 336);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 337);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 338);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 339);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 340);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 345);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 346);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 347);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 348);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 349);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 355);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 356);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 357);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 358);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 359);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 360);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 364);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 365);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 366);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 367);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 368);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 369);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 370);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 375);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 376);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 377);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 378);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 379);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 380);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 384);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 385);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 386);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 387);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 388);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 389);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 390);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 391);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 392);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 393);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 394);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 395);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 396);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 397);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 398);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 399);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 400);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 401);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 402);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 403);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 404);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 405);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 406);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 407);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 408);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 409);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 410);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 411);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 412);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 413);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 414);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 415);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 416);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 417);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 418);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 419);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 420);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 421);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 422);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 423);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 424);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 425);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 426);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 427);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 428);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 429);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 430);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 431);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 432);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 433);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 434);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 435);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 436);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 437);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 438);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 439);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 440);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 441);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 442);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 443);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 444);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 445);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 446);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 447);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 448);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 449);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 450);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 451);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 452);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 453);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 454);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 455);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 456);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 457);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 458);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 459);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 460);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 461);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 462);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 463);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 464);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 465);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 466);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 467);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 468);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 469);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 470);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 471);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 472);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 473);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 474);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 475);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 476);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 477);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 478);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 479);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 480);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 481);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 482);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 483);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 484);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 485);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 486);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 487);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 488);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 489);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 490);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 491);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 492);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 493);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 494);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 495);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 496);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 497);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 498);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 499);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 500);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 501);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 502);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 503);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 504);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 505);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 506);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 507);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 508);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 509);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 510);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 511);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 512);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 513);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 514);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 515);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 516);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 517);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 518);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 519);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 520);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 521);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 522);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 523);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 524);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 525);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 526);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 527);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 528);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 529);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 530);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 531);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 532);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 533);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 534);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 535);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 536);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 537);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 538);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 539);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 540);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Groups",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Comment", "Date", "Score" },
                values: new object[] { "Лабораторная №1", new DateTime(2026, 12, 11, 18, 39, 11, 208, DateTimeKind.Local).AddTicks(2182), 95 });

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Comment", "CourseId", "Date", "Score", "StudentId" },
                values: new object[] { "Проект Blazor", 3, new DateTime(2026, 12, 11, 18, 39, 11, 208, DateTimeKind.Local).AddTicks(2184), 100, 1 });

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Comment", "Date", "Score", "StudentId" },
                values: new object[] { "Контрольная работа", new DateTime(2026, 12, 11, 18, 39, 11, 208, DateTimeKind.Local).AddTicks(2186), 78, 2 });

            migrationBuilder.UpdateData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Comment", "CourseId", "Date", "Score", "StudentId" },
                values: new object[] { "Зачёт по SQL", 2, new DateTime(2026, 12, 11, 18, 39, 11, 208, DateTimeKind.Local).AddTicks(2187), 88, 3 });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2,
                column: "FullName",
                value: "Иванов Иван");

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FullName", "GroupId" },
                values: new object[] { "Смирнова Анна", 2 });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "FullName", "GroupId" },
                values: new object[] { "Петров Пётр", 2 });
        }
    }
}
