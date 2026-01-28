using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuestService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeCodeQuestConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Quests",
                type: "character varying(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldComputedColumnSql: "LPAD(' ', 5, '0')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Quests",
                type: "text",
                nullable: false,
                computedColumnSql: "LPAD(' ', 5, '0')",
                stored: true,
                oldClrType: typeof(string),
                oldType: "character varying(5)",
                oldMaxLength: 5);
        }
    }
}
