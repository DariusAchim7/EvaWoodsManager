using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdaugaCategoriiCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CuloareFata",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "CuloareFata",
                table: "CorpuriProiect");

            migrationBuilder.AlterColumn<string>(
                name: "FinisajMdf",
                table: "Produse",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CategorieCatalogId",
                table: "Produse",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Culoare",
                table: "Produse",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CategoriiCatalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nume = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Formular = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Ordine = table.Column<int>(type: "integer", nullable: false),
                    ServiciuAsociatId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriiCatalog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoriiCatalog_Produse_ServiciuAsociatId",
                        column: x => x.ServiciuAsociatId,
                        principalTable: "Produse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Produse_CategorieCatalogId",
                table: "Produse",
                column: "CategorieCatalogId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriiCatalog_Nume",
                table: "CategoriiCatalog",
                column: "Nume",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoriiCatalog_ServiciuAsociatId",
                table: "CategoriiCatalog",
                column: "ServiciuAsociatId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produse_CategoriiCatalog_CategorieCatalogId",
                table: "Produse",
                column: "CategorieCatalogId",
                principalTable: "CategoriiCatalog",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produse_CategoriiCatalog_CategorieCatalogId",
                table: "Produse");

            migrationBuilder.DropTable(
                name: "CategoriiCatalog");

            migrationBuilder.DropIndex(
                name: "IX_Produse_CategorieCatalogId",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "CategorieCatalogId",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "Culoare",
                table: "Produse");

            migrationBuilder.AlterColumn<string>(
                name: "FinisajMdf",
                table: "Produse",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(60)",
                oldMaxLength: 60,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CuloareFata",
                table: "Mobile",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CuloareFata",
                table: "CorpuriProiect",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
