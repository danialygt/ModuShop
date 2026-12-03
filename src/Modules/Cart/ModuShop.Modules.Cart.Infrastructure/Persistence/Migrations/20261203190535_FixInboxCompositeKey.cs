using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModuShop.Modules.Cart.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixInboxCompositeKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_InboxMessages",
                schema: "cart",
                table: "InboxMessages");

            migrationBuilder.DropIndex(
                name: "IX_InboxMessages_Id_Consumer",
                schema: "cart",
                table: "InboxMessages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InboxMessages",
                schema: "cart",
                table: "InboxMessages",
                columns: new[] { "Id", "Consumer" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_InboxMessages",
                schema: "cart",
                table: "InboxMessages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InboxMessages",
                schema: "cart",
                table: "InboxMessages",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_InboxMessages_Id_Consumer",
                schema: "cart",
                table: "InboxMessages",
                columns: new[] { "Id", "Consumer" },
                unique: true);
        }
    }
}
