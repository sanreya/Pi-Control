using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillExchange2.Data.Migrations
{
    /// <inheritdoc />
    public partial class MigrationName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_user",
                table: "user");

            migrationBuilder.DropPrimaryKey(
                name: "PK_skill",
                table: "skill");

            migrationBuilder.RenameTable(
                name: "userSkill",
                newName: "UserSkills");

            migrationBuilder.RenameTable(
                name: "user",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "skill",
                newName: "Skills");

            migrationBuilder.RenameTable(
                name: "requiredSkill",
                newName: "RequiredSkills");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserSkills",
                table: "UserSkills",
                columns: new[] { "UserId", "SkillId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "userID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Skills",
                table: "Skills",
                column: "SkillId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RequiredSkills",
                table: "RequiredSkills",
                columns: new[] { "UserId", "SkillId" });

            migrationBuilder.CreateIndex(
                name: "IX_UserSkills_SkillId",
                table: "UserSkills",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_RequiredSkills_SkillId",
                table: "RequiredSkills",
                column: "SkillId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequiredSkills_Skills_SkillId",
                table: "RequiredSkills",
                column: "SkillId",
                principalTable: "Skills",
                principalColumn: "SkillId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RequiredSkills_Users_UserId",
                table: "RequiredSkills",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "userID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSkills_Skills_SkillId",
                table: "UserSkills",
                column: "SkillId",
                principalTable: "Skills",
                principalColumn: "SkillId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSkills_Users_UserId",
                table: "UserSkills",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "userID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequiredSkills_Skills_SkillId",
                table: "RequiredSkills");

            migrationBuilder.DropForeignKey(
                name: "FK_RequiredSkills_Users_UserId",
                table: "RequiredSkills");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSkills_Skills_SkillId",
                table: "UserSkills");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSkills_Users_UserId",
                table: "UserSkills");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserSkills",
                table: "UserSkills");

            migrationBuilder.DropIndex(
                name: "IX_UserSkills_SkillId",
                table: "UserSkills");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Skills",
                table: "Skills");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RequiredSkills",
                table: "RequiredSkills");

            migrationBuilder.DropIndex(
                name: "IX_RequiredSkills_SkillId",
                table: "RequiredSkills");

            migrationBuilder.RenameTable(
                name: "UserSkills",
                newName: "userSkill");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "user");

            migrationBuilder.RenameTable(
                name: "Skills",
                newName: "skill");

            migrationBuilder.RenameTable(
                name: "RequiredSkills",
                newName: "requiredSkill");

            migrationBuilder.AddPrimaryKey(
                name: "PK_user",
                table: "user",
                column: "userID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_skill",
                table: "skill",
                column: "SkillId");
        }
    }
}
