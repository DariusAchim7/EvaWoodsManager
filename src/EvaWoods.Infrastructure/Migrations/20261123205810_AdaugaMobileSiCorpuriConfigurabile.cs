using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdaugaMobileSiCorpuriConfigurabile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsteGenerata",
                table: "Piese",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ModificataManual",
                table: "Piese",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Rol",
                table: "Piese",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AdancimeMm",
                table: "CorpuriProiect",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InaltimeMm",
                table: "CorpuriProiect",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LatimeMm",
                table: "CorpuriProiect",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MobilaId",
                table: "CorpuriProiect",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NrPolitiFixe",
                table: "CorpuriProiect",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NrPolitiMobile",
                table: "CorpuriProiect",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NrUsi",
                table: "CorpuriProiect",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Ordine",
                table: "CorpuriProiect",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Tip",
                table: "CorpuriProiect",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipUsa",
                table: "CorpuriProiect",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Mobile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProiectId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nume = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Ordine = table.Column<int>(type: "integer", nullable: false),
                    MaterialCorpId = table.Column<Guid>(type: "uuid", nullable: true),
                    CantCorpId = table.Column<Guid>(type: "uuid", nullable: true),
                    MaterialSpateId = table.Column<Guid>(type: "uuid", nullable: true),
                    MaterialFataId = table.Column<Guid>(type: "uuid", nullable: true),
                    CantFataId = table.Column<Guid>(type: "uuid", nullable: true),
                    TipUsaImplicit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    InaltimeSocluMm = table.Column<int>(type: "integer", nullable: false),
                    DataCreare = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mobile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mobile_Produse_CantCorpId",
                        column: x => x.CantCorpId,
                        principalTable: "Produse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Mobile_Produse_CantFataId",
                        column: x => x.CantFataId,
                        principalTable: "Produse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Mobile_Produse_MaterialCorpId",
                        column: x => x.MaterialCorpId,
                        principalTable: "Produse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Mobile_Produse_MaterialFataId",
                        column: x => x.MaterialFataId,
                        principalTable: "Produse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Mobile_Produse_MaterialSpateId",
                        column: x => x.MaterialSpateId,
                        principalTable: "Produse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Mobile_Proiecte_ProiectId",
                        column: x => x.ProiectId,
                        principalTable: "Proiecte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SetariConstructie",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GrosimePalMm = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    InaltimeBlatMm = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    LatimeLegaturaMm = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    JocUsaMm = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    RetragerePolitaMm = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    JocPolitaMobilaMm = table.Column<decimal>(type: "numeric(6,2)", nullable: false),
                    ReducereSpateMm = table.Column<decimal>(type: "numeric(6,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SetariConstructie", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CorpuriProiect_MobilaId",
                table: "CorpuriProiect",
                column: "MobilaId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_CantCorpId",
                table: "Mobile",
                column: "CantCorpId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_CantFataId",
                table: "Mobile",
                column: "CantFataId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_MaterialCorpId",
                table: "Mobile",
                column: "MaterialCorpId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_MaterialFataId",
                table: "Mobile",
                column: "MaterialFataId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_MaterialSpateId",
                table: "Mobile",
                column: "MaterialSpateId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_ProiectId",
                table: "Mobile",
                column: "ProiectId");

            migrationBuilder.AddForeignKey(
                name: "FK_CorpuriProiect_Mobile_MobilaId",
                table: "CorpuriProiect",
                column: "MobilaId",
                principalTable: "Mobile",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CorpuriProiect_Mobile_MobilaId",
                table: "CorpuriProiect");

            migrationBuilder.DropTable(
                name: "Mobile");

            migrationBuilder.DropTable(
                name: "SetariConstructie");

            migrationBuilder.DropIndex(
                name: "IX_CorpuriProiect_MobilaId",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "EsteGenerata",
                table: "Piese");

            migrationBuilder.DropColumn(
                name: "ModificataManual",
                table: "Piese");

            migrationBuilder.DropColumn(
                name: "Rol",
                table: "Piese");

            migrationBuilder.DropColumn(
                name: "AdancimeMm",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "InaltimeMm",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "LatimeMm",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "MobilaId",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "NrPolitiFixe",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "NrPolitiMobile",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "NrUsi",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "Ordine",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "Tip",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "TipUsa",
                table: "CorpuriProiect");
        }
    }
}
