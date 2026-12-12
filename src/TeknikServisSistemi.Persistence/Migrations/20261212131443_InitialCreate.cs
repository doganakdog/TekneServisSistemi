using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeknikServisSistemi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tekneler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                    KayitNumarasi = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    BoyMetre = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tekneler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServisTalepleri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TekneId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Baslik = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Durum = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                    OlusturulmaTarihi = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServisTalepleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServisTalepleri_Tekneler_TekneId",
                        column: x => x.TekneId,
                        principalTable: "Tekneler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BakimKalemleri",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    ServisTalebiId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Tutar = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakimKalemleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BakimKalemleri_ServisTalepleri_ServisTalebiId",
                        column: x => x.ServisTalebiId,
                        principalTable: "ServisTalepleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BakimKalemleri_ServisTalebiId",
                table: "BakimKalemleri",
                column: "ServisTalebiId");

            migrationBuilder.CreateIndex(
                name: "IX_ServisTalepleri_TekneId",
                table: "ServisTalepleri",
                column: "TekneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BakimKalemleri");

            migrationBuilder.DropTable(
                name: "ServisTalepleri");

            migrationBuilder.DropTable(
                name: "Tekneler");
        }
    }
}
