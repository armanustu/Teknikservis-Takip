using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YerindeTeknikServis.Migrations
{
    /// <inheritdoc />
    public partial class AddAsamalar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AsamaAciklama",
                table: "Asamalar",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Asamalar",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Gizle",
                table: "Asamalar",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Asamalar_ApplicationUserId",
                table: "Asamalar",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Asamalar_AspNetUsers_ApplicationUserId",
                table: "Asamalar",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Asamalar_AspNetUsers_ApplicationUserId",
                table: "Asamalar");

            migrationBuilder.DropIndex(
                name: "IX_Asamalar_ApplicationUserId",
                table: "Asamalar");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Asamalar");

            migrationBuilder.DropColumn(
                name: "Gizle",
                table: "Asamalar");

            migrationBuilder.AlterColumn<int>(
                name: "AsamaAciklama",
                table: "Asamalar",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
