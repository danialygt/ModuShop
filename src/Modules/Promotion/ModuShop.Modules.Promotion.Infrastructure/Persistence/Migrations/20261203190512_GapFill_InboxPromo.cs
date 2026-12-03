using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModuShop.Modules.Promotion.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class GapFill_InboxPromo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_InboxMessages",
                schema: "promotion",
                table: "InboxMessages");

            migrationBuilder.DropIndex(
                name: "IX_InboxMessages_Id_Consumer",
                schema: "promotion",
                table: "InboxMessages");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAtUtc",
                schema: "promotion",
                table: "PromotionRoots",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsageCount",
                schema: "promotion",
                table: "PromotionRoots",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UsageLimit",
                schema: "promotion",
                table: "PromotionRoots",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_InboxMessages",
                schema: "promotion",
                table: "InboxMessages",
                columns: new[] { "Id", "Consumer" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_InboxMessages",
                schema: "promotion",
                table: "InboxMessages");

            migrationBuilder.DropColumn(
                name: "ExpiresAtUtc",
                schema: "promotion",
                table: "PromotionRoots");

            migrationBuilder.DropColumn(
                name: "UsageCount",
                schema: "promotion",
                table: "PromotionRoots");

            migrationBuilder.DropColumn(
                name: "UsageLimit",
                schema: "promotion",
                table: "PromotionRoots");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InboxMessages",
                schema: "promotion",
                table: "InboxMessages",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_InboxMessages_Id_Consumer",
                schema: "promotion",
                table: "InboxMessages",
                columns: new[] { "Id", "Consumer" },
                unique: true);
        }
    }
}
