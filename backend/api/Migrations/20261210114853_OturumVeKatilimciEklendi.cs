using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class OturumVeKatilimciEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Oturumlar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                    HostKullaniciId = table.Column<Guid>(type: "uuid", nullable: false),
                    KatilimKodu = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Durum = table.Column<int>(type: "integer", nullable: false),
                    PuanlamaTuru = table.Column<int>(type: "integer", nullable: false),
                    IlerlemeTuru = table.Column<int>(type: "integer", nullable: false),
                    AktifSoruSirasi = table.Column<int>(type: "integer", nullable: true),
                    BaslamaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    BitisTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oturumlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Oturumlar_KullaniciGirisi_HostKullaniciId",
                        column: x => x.HostKullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Oturumlar_Quiz_QuizId",
                        column: x => x.QuizId,
                        principalTable: "Quiz",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OturumKatilimcilari",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OturumId = table.Column<Guid>(type: "uuid", nullable: false),
                    KullaniciId = table.Column<Guid>(type: "uuid", nullable: true),
                    GeciciMi = table.Column<bool>(type: "boolean", nullable: false),
                    TakmaAd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ToplamPuan = table.Column<int>(type: "integer", nullable: false),
                    BaglantiId = table.Column<string>(type: "text", nullable: true),
                    AyrilmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OturumKatilimcilari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OturumKatilimcilari_KullaniciGirisi_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "KullaniciGirisi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OturumKatilimcilari_Oturumlar_OturumId",
                        column: x => x.OturumId,
                        principalTable: "Oturumlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OturumKatilimcilari_KullaniciId",
                table: "OturumKatilimcilari",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_OturumKatilimcilari_OturumId_TakmaAd",
                table: "OturumKatilimcilari",
                columns: new[] { "OturumId", "TakmaAd" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_HostKullaniciId",
                table: "Oturumlar",
                column: "HostKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_KatilimKodu",
                table: "Oturumlar",
                column: "KatilimKodu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_QuizId",
                table: "Oturumlar",
                column: "QuizId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OturumKatilimcilari");

            migrationBuilder.DropTable(
                name: "Oturumlar");
        }
    }
}
