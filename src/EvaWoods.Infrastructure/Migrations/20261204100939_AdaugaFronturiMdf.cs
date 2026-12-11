using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdaugaFronturiMdf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FinisajMdf",
                table: "Produse",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModelMdf",
                table: "Produse",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TehnicaMdf",
                table: "Produse",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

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

            migrationBuilder.AddColumn<Guid>(
                name: "MaterialFataId",
                table: "CorpuriProiect",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CorpuriProiect_MaterialFataId",
                table: "CorpuriProiect",
                column: "MaterialFataId");

            migrationBuilder.AddForeignKey(
                name: "FK_CorpuriProiect_Produse_MaterialFataId",
                table: "CorpuriProiect",
                column: "MaterialFataId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CorpuriProiect_Produse_MaterialFataId",
                table: "CorpuriProiect");

            migrationBuilder.DropIndex(
                name: "IX_CorpuriProiect_MaterialFataId",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "FinisajMdf",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "ModelMdf",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "TehnicaMdf",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "CuloareFata",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "CuloareFata",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "MaterialFataId",
                table: "CorpuriProiect");
        }
    }
}
