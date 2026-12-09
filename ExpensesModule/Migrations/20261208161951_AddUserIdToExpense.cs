using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpensesModule.Migrations;

/// <inheritdoc />
public partial class _20261208161951_AddUserIdToExpense : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "UserId",
            table: "Expenses",
            type: "TEXT",
            nullable: true);

        migrationBuilder.UpdateData(
            table: "Expenses",
            keyColumn: "Id",
            keyValue: 1,
            column: "UserId",
            value: null);

        migrationBuilder.UpdateData(
            table: "Expenses",
            keyColumn: "Id",
            keyValue: 2,
            column: "UserId",
            value: null);

        migrationBuilder.UpdateData(
            table: "Expenses",
            keyColumn: "Id",
            keyValue: 3,
            column: "UserId",
            value: null);

        migrationBuilder.CreateIndex(
            name: "IX_Expenses_UserId",
            table: "Expenses",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_Expenses_AspNetUsers_UserId",
            table: "Expenses",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Expenses_AspNetUsers_UserId",
            table: "Expenses");

        migrationBuilder.DropIndex(
            name: "IX_Expenses_UserId",
            table: "Expenses");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Expenses");
    }
}
