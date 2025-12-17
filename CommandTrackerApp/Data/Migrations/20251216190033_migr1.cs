using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CommandTrackerApp.Migrations
{
    /// <inheritdoc />
    public partial class migr1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProjectItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PrivateStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProjectItemId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Persons_ProjectItems_ProjectItemId",
                        column: x => x.ProjectItemId,
                        principalTable: "ProjectItems",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AssignedMemberId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    StartedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinishedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProjectItemId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskItems_Persons_AssignedMemberId",
                        column: x => x.AssignedMemberId,
                        principalTable: "Persons",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskItems_ProjectItems_ProjectItemId",
                        column: x => x.ProjectItemId,
                        principalTable: "ProjectItems",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "ProjectItems",
                columns: new[] { "Id", "CreatedDate", "Description", "PrivateStatus", "Status", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(2873), "Создание алгоритмического аппарата", 1, 1, "Нахождение костного мозга" },
                    { 2, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(2896), "Создание сайта для накрутки лайков и комменатриев", 2, 1, "Создание сайта для накрутки" },
                    { 3, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(2898), "Создание управляемого квадрокоптера-гида", 1, 2, "Создание БПЛА-гида для туристов" }
                });

            migrationBuilder.InsertData(
                table: "Persons",
                columns: new[] { "Id", "FirstName", "LastName", "MiddleName", "Position", "ProjectItemId" },
                values: new object[,]
                {
                    { 101, "Мария", "Константиновна", "Костьянова", "Team лидер", 1 },
                    { 102, "Игорь", "Харисович", "Петросянов", "FrontEnd - разработчик", 1 },
                    { 201, "Евдокия", "Евгеньевна", "Маристина", "Веб - разработчик", 2 },
                    { 202, "Константин", "Васильевич", "Михайлов", "SMM - специалист", 2 },
                    { 301, "Дарина", "Данииловна", "Уриеновна", "Инжинер", 3 },
                    { 302, "Максим", "Данильевич", "Расторгуев", "Программист", 3 }
                });

            migrationBuilder.InsertData(
                table: "TaskItems",
                columns: new[] { "Id", "AssignedMemberId", "Description", "FinishedDate", "Name", "ProjectItemId", "StartedDate", "Status" },
                values: new object[,]
                {
                    { 1001, 101, "Распределить задачи между всеми", new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3091), "Распределение обязанностей", 1, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3090), 1 },
                    { 1002, 102, "Написать сайт для рекламы бизнес-логики", new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3100), "Пиар продукта", 1, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3099), 2 },
                    { 2001, 201, "Сверстать дизайн сайта", new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3103), "Вёрстка сайта", 2, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3102), 2 },
                    { 2002, 202, "Договориться о встрече с заказчиком", new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3106), "Догвориться о встрече", 2, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3105), 1 },
                    { 3001, 301, "Спаять плату контроллера датчика температуры", new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3109), "Спаивание платы", 3, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3108), 2 },
                    { 3002, 302, "Запрограммировать контроллер памяти речи", new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3112), "Запрограммировать контроллер", 3, new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3111), 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Persons_ProjectItemId",
                table: "Persons",
                column: "ProjectItemId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_AssignedMemberId",
                table: "TaskItems",
                column: "AssignedMemberId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_ProjectItemId",
                table: "TaskItems",
                column: "ProjectItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskItems");

            migrationBuilder.DropTable(
                name: "Persons");

            migrationBuilder.DropTable(
                name: "ProjectItems");
        }
    }
}
