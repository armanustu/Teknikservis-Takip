using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YerindeTeknikServis.Migrations
{
    /// <inheritdoc />
    public partial class AddUcretelendirmelerandSatisucrterlendirmeler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ucretlendirmeler_KdvTipleri_AlisKdvTipID",
                table: "Ucretlendirmeler");

            migrationBuilder.DropForeignKey(
                name: "FK_Ucretlendirmeler_KdvTipleri_SatisKdvTipID",
                table: "Ucretlendirmeler");

            migrationBuilder.AddForeignKey(
                name: "FK_Ucretlendirmeler_KdvTipleri_AlisKdvTipID",
                table: "Ucretlendirmeler",
                column: "AlisKdvTipID",
                principalTable: "KdvTipleri",
                principalColumn: "KdvTipID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Ucretlendirmeler_KdvTipleri_SatisKdvTipID",
                table: "Ucretlendirmeler",
                column: "SatisKdvTipID",
                principalTable: "KdvTipleri",
                principalColumn: "KdvTipID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ucretlendirmeler_KdvTipleri_AlisKdvTipID",
                table: "Ucretlendirmeler");

            migrationBuilder.DropForeignKey(
                name: "FK_Ucretlendirmeler_KdvTipleri_SatisKdvTipID",
                table: "Ucretlendirmeler");

            migrationBuilder.AddForeignKey(
                name: "FK_Ucretlendirmeler_KdvTipleri_AlisKdvTipID",
                table: "Ucretlendirmeler",
                column: "AlisKdvTipID",
                principalTable: "KdvTipleri",
                principalColumn: "KdvTipID");

            migrationBuilder.AddForeignKey(
                name: "FK_Ucretlendirmeler_KdvTipleri_SatisKdvTipID",
                table: "Ucretlendirmeler",
                column: "SatisKdvTipID",
                principalTable: "KdvTipleri",
                principalColumn: "KdvTipID");
        }
    }
}
