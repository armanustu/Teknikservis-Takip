using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YerindeTeknikServis.Migrations
{
    /// <inheritdoc />
    public partial class DeleteUcretledirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ucretlendirmeler");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ucretlendirmeler",
                columns: table => new
                {
                    UcretlendirmeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlisKdvTipID = table.Column<int>(type: "int", nullable: true),
                    AlisParaTipID = table.Column<int>(type: "int", nullable: true),
                    SatisKdvTipID = table.Column<int>(type: "int", nullable: true),
                    SatisParaTipID = table.Column<int>(type: "int", nullable: true),
                    ServisID = table.Column<int>(type: "int", nullable: true),
                    UrunTipID = table.Column<int>(type: "int", nullable: true),
                    AlisFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    KdvTipID = table.Column<int>(type: "int", nullable: true),
                    SatisFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ServisRaporundaGizle = table.Column<bool>(type: "bit", nullable: false),
                    UrunModeli = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrunSeriNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrunTanimi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ucretlendirmeler", x => x.UcretlendirmeID);
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_KdvTipleri_AlisKdvTipID",
                        column: x => x.AlisKdvTipID,
                        principalTable: "KdvTipleri",
                        principalColumn: "KdvTipID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_KdvTipleri_KdvTipID",
                        column: x => x.KdvTipID,
                        principalTable: "KdvTipleri",
                        principalColumn: "KdvTipID");
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_KdvTipleri_SatisKdvTipID",
                        column: x => x.SatisKdvTipID,
                        principalTable: "KdvTipleri",
                        principalColumn: "KdvTipID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_ParaTipleri_AlisParaTipID",
                        column: x => x.AlisParaTipID,
                        principalTable: "ParaTipleri",
                        principalColumn: "ParaTipID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_ParaTipleri_SatisParaTipID",
                        column: x => x.SatisParaTipID,
                        principalTable: "ParaTipleri",
                        principalColumn: "ParaTipID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_Servisler_ServisID",
                        column: x => x.ServisID,
                        principalTable: "Servisler",
                        principalColumn: "ServisID");
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_UrunTipler_UrunTipID",
                        column: x => x.UrunTipID,
                        principalTable: "UrunTipler",
                        principalColumn: "UrunTipID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_AlisKdvTipID",
                table: "Ucretlendirmeler",
                column: "AlisKdvTipID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_AlisParaTipID",
                table: "Ucretlendirmeler",
                column: "AlisParaTipID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_KdvTipID",
                table: "Ucretlendirmeler",
                column: "KdvTipID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_SatisKdvTipID",
                table: "Ucretlendirmeler",
                column: "SatisKdvTipID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_SatisParaTipID",
                table: "Ucretlendirmeler",
                column: "SatisParaTipID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_ServisID",
                table: "Ucretlendirmeler",
                column: "ServisID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_UrunTipID",
                table: "Ucretlendirmeler",
                column: "UrunTipID");
        }
    }
}
