using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YerindeTeknikServis.Migrations
{
    /// <inheritdoc />
    public partial class removetest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "test",
                table: "Servisler");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "test",
                table: "Servisler",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
