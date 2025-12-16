using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace U2_W3_D1_Epicode_API.Migrations
{
    /// <inheritdoc />
    public partial class SettingDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentProfile_Students_StudentId",
                table: "StudentProfile");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentProfile",
                table: "StudentProfile");

            migrationBuilder.RenameTable(
                name: "StudentProfile",
                newName: "StudentProfiles");

            migrationBuilder.RenameIndex(
                name: "IX_StudentProfile_StudentId",
                table: "StudentProfiles",
                newName: "IX_StudentProfiles_StudentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentProfiles",
                table: "StudentProfiles",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentProfiles_Students_StudentId",
                table: "StudentProfiles",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentProfiles_Students_StudentId",
                table: "StudentProfiles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentProfiles",
                table: "StudentProfiles");

            migrationBuilder.RenameTable(
                name: "StudentProfiles",
                newName: "StudentProfile");

            migrationBuilder.RenameIndex(
                name: "IX_StudentProfiles_StudentId",
                table: "StudentProfile",
                newName: "IX_StudentProfile_StudentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentProfile",
                table: "StudentProfile",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentProfile_Students_StudentId",
                table: "StudentProfile",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
