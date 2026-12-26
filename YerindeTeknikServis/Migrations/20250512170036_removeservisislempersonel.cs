using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YerindeTeknikServis.Migrations
{
    /// <inheritdoc />
    public partial class removeservisislempersonel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServisIslemPersoneller");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ServisIslemPersoneller",
                columns: table => new
                {
                    ServisIslemPersonelID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ServisID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServisIslemPersoneller", x => x.ServisIslemPersonelID);
                    table.ForeignKey(
                        name: "FK_ServisIslemPersoneller_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServisIslemPersoneller_Servisler_ServisID",
                        column: x => x.ServisID,
                        principalTable: "Servisler",
                        principalColumn: "ServisID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServisIslemPersoneller_ApplicationUserId",
                table: "ServisIslemPersoneller",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ServisIslemPersoneller_ServisID",
                table: "ServisIslemPersoneller",
                column: "ServisID");
        }
    }
}
