using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdaugaTipComponentaSiNecesarFeronerie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BaraBlatMm",
                table: "SetariConstructie",
                type: "numeric(8,2)",
                nullable: false,
                defaultValue: 4100m);

            migrationBuilder.AddColumn<decimal>(
                name: "BaraSocluMm",
                table: "SetariConstructie",
                type: "numeric(8,2)",
                nullable: false,
                defaultValue: 4000m);

            migrationBuilder.AddColumn<decimal>(
                name: "LatimeUsaBalamaExtraMm",
                table: "SetariConstructie",
                type: "numeric(8,2)",
                nullable: false,
                defaultValue: 600m);

            migrationBuilder.AddColumn<int>(
                name: "PicioarePerCorp",
                table: "SetariConstructie",
                type: "integer",
                nullable: false,
                defaultValue: 4);

            migrationBuilder.AddColumn<decimal>(
                name: "PragBalama2Mm",
                table: "SetariConstructie",
                type: "numeric(8,2)",
                nullable: false,
                defaultValue: 900m);

            migrationBuilder.AddColumn<decimal>(
                name: "PragBalama3Mm",
                table: "SetariConstructie",
                type: "numeric(8,2)",
                nullable: false,
                defaultValue: 1600m);

            migrationBuilder.AddColumn<decimal>(
                name: "PragBalama4Mm",
                table: "SetariConstructie",
                type: "numeric(8,2)",
                nullable: false,
                defaultValue: 2000m);

            migrationBuilder.AddColumn<decimal>(
                name: "PragBalama5Mm",
                table: "SetariConstructie",
                type: "numeric(8,2)",
                nullable: false,
                defaultValue: 2400m);

            migrationBuilder.AddColumn<decimal>(
                name: "SpecificatieMm",
                table: "Produse",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipComponenta",
                table: "Produse",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BalamaProdusId",
                table: "Mobile",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BlatProdusId",
                table: "Mobile",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ManerProdusId",
                table: "Mobile",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PiciorProdusId",
                table: "Mobile",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SocluPlasticProdusId",
                table: "Mobile",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_BalamaProdusId",
                table: "Mobile",
                column: "BalamaProdusId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_BlatProdusId",
                table: "Mobile",
                column: "BlatProdusId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_ManerProdusId",
                table: "Mobile",
                column: "ManerProdusId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_PiciorProdusId",
                table: "Mobile",
                column: "PiciorProdusId");

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_SocluPlasticProdusId",
                table: "Mobile",
                column: "SocluPlasticProdusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Mobile_Produse_BalamaProdusId",
                table: "Mobile",
                column: "BalamaProdusId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Mobile_Produse_BlatProdusId",
                table: "Mobile",
                column: "BlatProdusId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Mobile_Produse_ManerProdusId",
                table: "Mobile",
                column: "ManerProdusId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Mobile_Produse_PiciorProdusId",
                table: "Mobile",
                column: "PiciorProdusId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Mobile_Produse_SocluPlasticProdusId",
                table: "Mobile",
                column: "SocluPlasticProdusId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mobile_Produse_BalamaProdusId",
                table: "Mobile");

            migrationBuilder.DropForeignKey(
                name: "FK_Mobile_Produse_BlatProdusId",
                table: "Mobile");

            migrationBuilder.DropForeignKey(
                name: "FK_Mobile_Produse_ManerProdusId",
                table: "Mobile");

            migrationBuilder.DropForeignKey(
                name: "FK_Mobile_Produse_PiciorProdusId",
                table: "Mobile");

            migrationBuilder.DropForeignKey(
                name: "FK_Mobile_Produse_SocluPlasticProdusId",
                table: "Mobile");

            migrationBuilder.DropIndex(
                name: "IX_Mobile_BalamaProdusId",
                table: "Mobile");

            migrationBuilder.DropIndex(
                name: "IX_Mobile_BlatProdusId",
                table: "Mobile");

            migrationBuilder.DropIndex(
                name: "IX_Mobile_ManerProdusId",
                table: "Mobile");

            migrationBuilder.DropIndex(
                name: "IX_Mobile_PiciorProdusId",
                table: "Mobile");

            migrationBuilder.DropIndex(
                name: "IX_Mobile_SocluPlasticProdusId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "BaraBlatMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "BaraSocluMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "LatimeUsaBalamaExtraMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "PicioarePerCorp",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "PragBalama2Mm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "PragBalama3Mm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "PragBalama4Mm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "PragBalama5Mm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "SpecificatieMm",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "TipComponenta",
                table: "Produse");

            migrationBuilder.DropColumn(
                name: "BalamaProdusId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "BlatProdusId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "ManerProdusId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "PiciorProdusId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "SocluPlasticProdusId",
                table: "Mobile");
        }
    }
}
