using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PromptVault.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CS41244_AddOwnerUserIdIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Prompts_OwnerUserId",
                table: "Prompts",
                column: "OwnerUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Prompts_OwnerUserId",
                table: "Prompts");
        }
    }
}
