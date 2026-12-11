using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdaugaCorpCuSertare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AdaosLateralCutieMm",
                table: "SetariConstructie",
                type: "numeric(6,2)",
                nullable: false,
                defaultValue: 3m);

            migrationBuilder.AddColumn<decimal>(
                name: "DeducereGlisieraBileMm",
                table: "SetariConstructie",
                type: "numeric(6,2)",
                nullable: false,
                defaultValue: 26m);

            migrationBuilder.AddColumn<decimal>(
                name: "InaltimeFrontMicMm",
                table: "SetariConstructie",
                type: "numeric(6,2)",
                nullable: false,
                defaultValue: 160m);

            migrationBuilder.AddColumn<decimal>(
                name: "JocAdancimeGlisieraMm",
                table: "SetariConstructie",
                type: "numeric(6,2)",
                nullable: false,
                defaultValue: 5m);

            migrationBuilder.AddColumn<decimal>(
                name: "ReducereInaltimeCutieMm",
                table: "SetariConstructie",
                type: "numeric(6,2)",
                nullable: false,
                defaultValue: 40m);

            migrationBuilder.AddColumn<Guid>(
                name: "GlisieraProdusId",
                table: "Mobile",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MaterialFundSertarId",
                table: "Mobile",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InaltimeFrontMicMm",
                table: "CorpuriProiect",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NrSertare",
                table: "CorpuriProiect",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NrSertareMici",
                table: "CorpuriProiect",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_GlisieraProdusId",
                table: "Mobile",
                column: "GlisieraProdusId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_MaterialFundSertarId",
                table: "Mobile",
                column: "MaterialFundSertarId");

            migrationBuilder.AddForeignKey(
                name: "FK_Mobile_Produse_GlisieraProdusId",
                table: "Mobile",
                column: "GlisieraProdusId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Mobile_Produse_MaterialFundSertarId",
                table: "Mobile",
                column: "MaterialFundSertarId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mobile_Produse_GlisieraProdusId",
                table: "Mobile");

            migrationBuilder.DropForeignKey(
                name: "FK_Mobile_Produse_MaterialFundSertarId",
                table: "Mobile");

            migrationBuilder.DropIndex(
                name: "IX_Mobile_GlisieraProdusId",
                table: "Mobile");

            migrationBuilder.DropIndex(
                name: "IX_Mobile_MaterialFundSertarId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "AdaosLateralCutieMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "DeducereGlisieraBileMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "InaltimeFrontMicMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "JocAdancimeGlisieraMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "ReducereInaltimeCutieMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "GlisieraProdusId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "MaterialFundSertarId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "InaltimeFrontMicMm",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "NrSertare",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "NrSertareMici",
                table: "CorpuriProiect");
        }
    }
}
