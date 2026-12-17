using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinanceTracker.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistoryLOgs_Users_UserId",
                table: "HistoryLOgs");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_UserId",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HistoryLOgs",
                table: "HistoryLOgs");

            migrationBuilder.RenameTable(
                name: "HistoryLOgs",
                newName: "HistoryLogs");

            migrationBuilder.RenameIndex(
                name: "IX_HistoryLOgs_UserId",
                table: "HistoryLogs",
                newName: "IX_HistoryLogs_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HistoryLogs",
                table: "HistoryLogs",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId_Date",
                table: "Transactions",
                columns: new[] { "UserId", "Date" });

            migrationBuilder.AddForeignKey(
                name: "FK_HistoryLogs_Users_UserId",
                table: "HistoryLogs",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistoryLogs_Users_UserId",
                table: "HistoryLogs");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_UserId_Date",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_HistoryLogs",
                table: "HistoryLogs");

            migrationBuilder.RenameTable(
                name: "HistoryLogs",
                newName: "HistoryLOgs");

            migrationBuilder.RenameIndex(
                name: "IX_HistoryLogs_UserId",
                table: "HistoryLOgs",
                newName: "IX_HistoryLOgs_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_HistoryLOgs",
                table: "HistoryLOgs",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserId",
                table: "Transactions",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_HistoryLOgs_Users_UserId",
                table: "HistoryLOgs",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
