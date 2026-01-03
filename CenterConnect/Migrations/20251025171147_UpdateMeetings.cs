using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CenterConnect.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMeetings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuestionId1",
                table: "Meetings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Meetings_QuestionId1",
                table: "Meetings",
                column: "QuestionId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Meetings_Questions_QuestionId1",
                table: "Meetings",
                column: "QuestionId1",
                principalTable: "Questions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Meetings_Questions_QuestionId1",
                table: "Meetings");

            migrationBuilder.DropIndex(
                name: "IX_Meetings_QuestionId1",
                table: "Meetings");

            migrationBuilder.DropColumn(
                name: "QuestionId1",
                table: "Meetings");
        }
    }
}
