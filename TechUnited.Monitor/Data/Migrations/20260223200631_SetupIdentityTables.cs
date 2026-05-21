using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechUnited.Monitor.Migrations
{
    /// <inheritdoc />
    public partial class SetupIdentityTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_DeviceLogs_Timestamp",
                table: "DeviceLogs",
                column: "Timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DeviceLogs_Timestamp",
                table: "DeviceLogs");
        }
    }
}
