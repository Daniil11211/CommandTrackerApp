using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommandTrackerApp.Migrations
{
    /// <inheritdoc />
    public partial class migr2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Persons_ProjectItems_ProjectItemId",
                table: "Persons");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskItems_ProjectItems_ProjectItemId",
                table: "TaskItems");

            migrationBuilder.AlterColumn<int>(
                name: "ProjectItemId",
                table: "TaskItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ProjectItemId",
                table: "Persons",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ProjectItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2376));

            migrationBuilder.UpdateData(
                table: "ProjectItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2402));

            migrationBuilder.UpdateData(
                table: "ProjectItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2404));

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 1001,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2703), new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2702) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 1002,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2707), new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2706) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 2001,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2710), new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2709) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 2002,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2715), new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2714) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 3001,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2718), new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2717) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 3002,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2720), new DateTime(2025, 12, 17, 9, 11, 10, 464, DateTimeKind.Local).AddTicks(2719) });

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_ProjectItems_ProjectItemId",
                table: "Persons",
                column: "ProjectItemId",
                principalTable: "ProjectItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskItems_ProjectItems_ProjectItemId",
                table: "TaskItems",
                column: "ProjectItemId",
                principalTable: "ProjectItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Persons_ProjectItems_ProjectItemId",
                table: "Persons");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskItems_ProjectItems_ProjectItemId",
                table: "TaskItems");

            migrationBuilder.AlterColumn<int>(
                name: "ProjectItemId",
                table: "TaskItems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ProjectItemId",
                table: "Persons",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "ProjectItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(2873));

            migrationBuilder.UpdateData(
                table: "ProjectItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(2896));

            migrationBuilder.UpdateData(
                table: "ProjectItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(2898));

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 1001,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3091), new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3090) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 1002,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3100), new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3099) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 2001,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3103), new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3102) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 2002,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3106), new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3105) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 3001,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3109), new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3108) });

            migrationBuilder.UpdateData(
                table: "TaskItems",
                keyColumn: "Id",
                keyValue: 3002,
                columns: new[] { "FinishedDate", "StartedDate" },
                values: new object[] { new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3112), new DateTime(2025, 12, 17, 0, 0, 30, 254, DateTimeKind.Local).AddTicks(3111) });

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_ProjectItems_ProjectItemId",
                table: "Persons",
                column: "ProjectItemId",
                principalTable: "ProjectItems",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskItems_ProjectItems_ProjectItemId",
                table: "TaskItems",
                column: "ProjectItemId",
                principalTable: "ProjectItems",
                principalColumn: "Id");
        }
    }
}
