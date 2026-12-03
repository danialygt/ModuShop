using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModuShop.Modules.Reporting.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixInboxCompositeKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_InboxMessages",
                schema: "reporting",
                table: "InboxMessages");

            migrationBuilder.DropIndex(
                name: "IX_InboxMessages_Id_Consumer",
                schema: "reporting",
                table: "InboxMessages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InboxMessages",
                schema: "reporting",
                table: "InboxMessages",
                columns: new[] { "Id", "Consumer" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_InboxMessages",
                schema: "reporting",
                table: "InboxMessages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InboxMessages",
                schema: "reporting",
                table: "InboxMessages",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_InboxMessages_Id_Consumer",
                schema: "reporting",
                table: "InboxMessages",
                columns: new[] { "Id", "Consumer" },
                unique: true);
        }
    }
}
