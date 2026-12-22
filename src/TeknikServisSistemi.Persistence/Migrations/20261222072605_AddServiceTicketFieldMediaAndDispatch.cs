using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace TeknikServisSistemi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceTicketFieldMediaAndDispatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AuthorizedPersonName",
                table: "ServiceTickets",
                type: "varchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "ServiceTickets",
                type: "varchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "ServiceTickets",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "InvoicedAt",
                table: "ServiceTickets",
                type: "datetime",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddColumn<bool>(
                name: "IsInvoiced",
                table: "ServiceTickets",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "LaborAmount",
                table: "ServiceTickets",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PartsAmount",
                table: "ServiceTickets",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "RecipientEmail",
                table: "ServiceTickets",
                type: "varchar(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecipientPhone",
                table: "ServiceTickets",
                type: "varchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignaturePath",
                table: "ServiceTickets",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TechnicianId",
                table: "ServiceTickets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TicketNumber",
                table: "ServiceTickets",
                type: "varchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAmount",
                table: "ServiceTickets",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

                    migrationBuilder.AddColumn<DateTimeOffset>(
                name: "UpdatedAt",
                table: "ServiceTickets",
                type: "datetime",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");


            migrationBuilder.CreateTable(
                name: "ServiceDispatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ServiceTicketId = table.Column<int>(type: "int", nullable: false),
                    Channel = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Recipient = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false),
                    SentAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceDispatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceDispatches_ServiceTickets_ServiceTicketId",
                        column: x => x.ServiceTicketId,
                        principalTable: "ServiceTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ServicePhotos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ServiceTicketId = table.Column<int>(type: "int", nullable: false),
                    Stage = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false),
                    FilePath = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Caption = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    UploadedAt = table.Column<DateTimeOffset>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicePhotos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServicePhotos_ServiceTickets_ServiceTicketId",
                        column: x => x.ServiceTicketId,
                        principalTable: "ServiceTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_BoatId_CreatedAt",
                table: "ServiceTickets",
                columns: new[] { "BoatId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_Status_CreatedAt",
                table: "ServiceTickets",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_TechnicianId",
                table: "ServiceTickets",
                column: "TechnicianId");

            migrationBuilder.Sql(@"
                UPDATE ServiceTickets
                SET TicketNumber = CONCAT('SRV-2026-', LPAD(Id, 4, '0'))
                WHERE TicketNumber IS NULL OR TicketNumber = '';
            ");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_TicketNumber",
                table: "ServiceTickets",
                column: "TicketNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceDispatches_ServiceTicketId_SentAt",
                table: "ServiceDispatches",
                columns: new[] { "ServiceTicketId", "SentAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ServicePhotos_ServiceTicketId",
                table: "ServicePhotos",
                column: "ServiceTicketId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTickets_Users_TechnicianId",
                table: "ServiceTickets",
                column: "TechnicianId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTickets_Users_TechnicianId",
                table: "ServiceTickets");

            migrationBuilder.DropTable(
                name: "ServiceDispatches");

            migrationBuilder.DropTable(
                name: "ServicePhotos");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_BoatId_CreatedAt",
                table: "ServiceTickets");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_Status_CreatedAt",
                table: "ServiceTickets");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_TechnicianId",
                table: "ServiceTickets");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_TicketNumber",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "AuthorizedPersonName",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "InvoicedAt",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "IsInvoiced",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "LaborAmount",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "PartsAmount",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "RecipientEmail",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "RecipientPhone",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "SignaturePath",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "TechnicianId",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "TicketNumber",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "ServiceTickets");
        }
    }
}
