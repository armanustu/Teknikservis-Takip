using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YerindeTeknikServis.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "islemYapanPersoneller",
                columns: table => new
                {
                    islemYapanPersonelID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    islemYapanPersonelAdi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_islemYapanPersoneller", x => x.islemYapanPersonelID);
                });

            migrationBuilder.CreateTable(
                name: "KategoriServisTypelar",
                columns: table => new
                {
                    ServisTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriServisTypeAdi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KategoriServisTypelar", x => x.ServisTypeID);
                });

            migrationBuilder.CreateTable(
                name: "KayitTipleri",
                columns: table => new
                {
                    KayitTipiID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KayitTipAdi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KayitTipleri", x => x.KayitTipiID);
                });

            migrationBuilder.CreateTable(
                name: "KdvTipleri",
                columns: table => new
                {
                    KdvTipID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KdvTipAdi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KdvTipleri", x => x.KdvTipID);
                });

            migrationBuilder.CreateTable(
                name: "ParaTipleri",
                columns: table => new
                {
                    ParaTipID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParaTipAdi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParaTipleri", x => x.ParaTipID);
                });

            migrationBuilder.CreateTable(
                name: "ServisDurumlar",
                columns: table => new
                {
                    ServisDurumID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServisDurumAdi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServisDurumlar", x => x.ServisDurumID);
                });

            migrationBuilder.CreateTable(
                name: "TahsilatDurumuTipler",
                columns: table => new
                {
                    TahsilatDurumID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DurumAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TahsilatDurumuTipler", x => x.TahsilatDurumID);
                });

            migrationBuilder.CreateTable(
                name: "UrunTipler",
                columns: table => new
                {
                    UrunTipID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunTipAdi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrunTipler", x => x.UrunTipID);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    MusteriID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MusteriAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gsm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriIl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriIlce = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriAdres = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KayitNo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MusteriTcNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KayitTipiID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.MusteriID);
                    table.ForeignKey(
                        name: "FK_Musteriler_KayitTipleri_KayitTipiID",
                        column: x => x.KayitTipiID,
                        principalTable: "KayitTipleri",
                        principalColumn: "KayitTipiID");
                });

            migrationBuilder.CreateTable(
                name: "Departmanlar",
                columns: table => new
                {
                    DepartmanID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmanAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YetkiliKisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DahiliNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gsm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departmanlar", x => x.DepartmanID);
                    table.ForeignKey(
                        name: "FK_Departmanlar_Musteriler_MusteriID",
                        column: x => x.MusteriID,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MusteriIletisimler",
                columns: table => new
                {
                    MusteriIletisimID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SabitHat1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SabitHat2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriFax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriDigeriletisim = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MusteriIletisimler", x => x.MusteriIletisimID);
                    table.ForeignKey(
                        name: "FK_MusteriIletisimler_Musteriler_MusteriID",
                        column: x => x.MusteriID,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriID");
                });

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    UrunID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunMarkasi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrunModeli = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrunSeriNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusteriID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.UrunID);
                    table.ForeignKey(
                        name: "FK_Urunler_Musteriler_MusteriID",
                        column: x => x.MusteriID,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Servisler",
                columns: table => new
                {
                    ServisID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MusteriID = table.Column<int>(type: "int", nullable: true),
                    ServisKonusu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServisAciklamasi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrunIncelemesi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeslimAlinanAksesuar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServisDurumID = table.Column<int>(type: "int", nullable: true),
                    ServisTypeID = table.Column<int>(type: "int", nullable: true),
                    DepartmanID = table.Column<int>(type: "int", nullable: true),
                    UrunID = table.Column<int>(type: "int", nullable: false),
                    MusteriID1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servisler", x => x.ServisID);
                    table.ForeignKey(
                        name: "FK_Servisler_Departmanlar_DepartmanID",
                        column: x => x.DepartmanID,
                        principalTable: "Departmanlar",
                        principalColumn: "DepartmanID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Servisler_KategoriServisTypelar_ServisTypeID",
                        column: x => x.ServisTypeID,
                        principalTable: "KategoriServisTypelar",
                        principalColumn: "ServisTypeID");
                    table.ForeignKey(
                        name: "FK_Servisler_Musteriler_MusteriID",
                        column: x => x.MusteriID,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Servisler_Musteriler_MusteriID1",
                        column: x => x.MusteriID1,
                        principalTable: "Musteriler",
                        principalColumn: "MusteriID");
                    table.ForeignKey(
                        name: "FK_Servisler_ServisDurumlar_ServisDurumID",
                        column: x => x.ServisDurumID,
                        principalTable: "ServisDurumlar",
                        principalColumn: "ServisDurumID");
                    table.ForeignKey(
                        name: "FK_Servisler_Urunler_UrunID",
                        column: x => x.UrunID,
                        principalTable: "Urunler",
                        principalColumn: "UrunID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Asamalar",
                columns: table => new
                {
                    AsamaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AsamaAciklama = table.Column<int>(type: "int", nullable: false),
                    ServisID = table.Column<int>(type: "int", nullable: true),
                    AsamaDateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asamalar", x => x.AsamaID);
                    table.ForeignKey(
                        name: "FK_Asamalar_Servisler_ServisID",
                        column: x => x.ServisID,
                        principalTable: "Servisler",
                        principalColumn: "ServisID");
                });

            migrationBuilder.CreateTable(
                name: "ServisIslemPersoneller",
                columns: table => new
                {
                    ServisID = table.Column<int>(type: "int", nullable: false),
                    islemYapanPersonelID = table.Column<int>(type: "int", nullable: false),
                    IslemTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServisIslemPersoneller", x => new { x.ServisID, x.islemYapanPersonelID });
                    table.ForeignKey(
                        name: "FK_ServisIslemPersoneller_Servisler_ServisID",
                        column: x => x.ServisID,
                        principalTable: "Servisler",
                        principalColumn: "ServisID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServisIslemPersoneller_islemYapanPersoneller_islemYapanPersonelID",
                        column: x => x.islemYapanPersonelID,
                        principalTable: "islemYapanPersoneller",
                        principalColumn: "islemYapanPersonelID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tahsilatlar",
                columns: table => new
                {
                    TahsilatID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TahsilatAciklamasi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TahsilatDurumID = table.Column<int>(type: "int", nullable: false),
                    ServisID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tahsilatlar", x => x.TahsilatID);
                    table.ForeignKey(
                        name: "FK_Tahsilatlar_Servisler_ServisID",
                        column: x => x.ServisID,
                        principalTable: "Servisler",
                        principalColumn: "ServisID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tahsilatlar_TahsilatDurumuTipler_TahsilatDurumID",
                        column: x => x.TahsilatDurumID,
                        principalTable: "TahsilatDurumuTipler",
                        principalColumn: "TahsilatDurumID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ucretlendirmeler",
                columns: table => new
                {
                    UcretlendirmeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunSeriNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrunTipID = table.Column<int>(type: "int", nullable: true),
                    UrunTanimi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UrunModeli = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParaTipID = table.Column<int>(type: "int", nullable: true),
                    KdvTipID = table.Column<int>(type: "int", nullable: true),
                    ServisID = table.Column<int>(type: "int", nullable: true),
                    AlisFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SatisFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ServisRaporundaGizle = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ucretlendirmeler", x => x.UcretlendirmeID);
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_KdvTipleri_KdvTipID",
                        column: x => x.KdvTipID,
                        principalTable: "KdvTipleri",
                        principalColumn: "KdvTipID");
                    table.ForeignKey(
                        name: "FK_Ucretlendirmeler_ParaTipleri_ParaTipID",
                        column: x => x.ParaTipID,
                        principalTable: "ParaTipleri",
                        principalColumn: "ParaTipID");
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
                name: "IX_Asamalar_ServisID",
                table: "Asamalar",
                column: "ServisID");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Departmanlar_MusteriID",
                table: "Departmanlar",
                column: "MusteriID");

            migrationBuilder.CreateIndex(
                name: "IX_MusteriIletisimler_MusteriID",
                table: "MusteriIletisimler",
                column: "MusteriID");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_KayitTipiID",
                table: "Musteriler",
                column: "KayitTipiID");

            migrationBuilder.CreateIndex(
                name: "IX_ServisIslemPersoneller_islemYapanPersonelID",
                table: "ServisIslemPersoneller",
                column: "islemYapanPersonelID");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_DepartmanID",
                table: "Servisler",
                column: "DepartmanID");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_MusteriID",
                table: "Servisler",
                column: "MusteriID");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_MusteriID1",
                table: "Servisler",
                column: "MusteriID1");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_ServisDurumID",
                table: "Servisler",
                column: "ServisDurumID");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_ServisTypeID",
                table: "Servisler",
                column: "ServisTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_UrunID",
                table: "Servisler",
                column: "UrunID");

            migrationBuilder.CreateIndex(
                name: "IX_Tahsilatlar_ServisID",
                table: "Tahsilatlar",
                column: "ServisID");

            migrationBuilder.CreateIndex(
                name: "IX_Tahsilatlar_TahsilatDurumID",
                table: "Tahsilatlar",
                column: "TahsilatDurumID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_KdvTipID",
                table: "Ucretlendirmeler",
                column: "KdvTipID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_ParaTipID",
                table: "Ucretlendirmeler",
                column: "ParaTipID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_ServisID",
                table: "Ucretlendirmeler",
                column: "ServisID");

            migrationBuilder.CreateIndex(
                name: "IX_Ucretlendirmeler_UrunTipID",
                table: "Ucretlendirmeler",
                column: "UrunTipID");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_MusteriID",
                table: "Urunler",
                column: "MusteriID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Asamalar");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "MusteriIletisimler");

            migrationBuilder.DropTable(
                name: "ServisIslemPersoneller");

            migrationBuilder.DropTable(
                name: "Tahsilatlar");

            migrationBuilder.DropTable(
                name: "Ucretlendirmeler");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "islemYapanPersoneller");

            migrationBuilder.DropTable(
                name: "TahsilatDurumuTipler");

            migrationBuilder.DropTable(
                name: "KdvTipleri");

            migrationBuilder.DropTable(
                name: "ParaTipleri");

            migrationBuilder.DropTable(
                name: "Servisler");

            migrationBuilder.DropTable(
                name: "UrunTipler");

            migrationBuilder.DropTable(
                name: "Departmanlar");

            migrationBuilder.DropTable(
                name: "KategoriServisTypelar");

            migrationBuilder.DropTable(
                name: "ServisDurumlar");

            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "KayitTipleri");
        }
    }
}
