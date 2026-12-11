using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdaugaCorpSuspendat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ReducereHotaMm",
                table: "SetariConstructie",
                type: "numeric(6,2)",
                nullable: false,
                defaultValue: 45m);

            migrationBuilder.AddColumn<int>(
                name: "SuportiSuspendarePerCorp",
                table: "SetariConstructie",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<Guid>(
                name: "SuportSuspendareProdusId",
                table: "Mobile",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EsteHota",
                table: "CorpuriProiect",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "InaltimeMontareMm",
                table: "CorpuriProiect",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mobile_SuportSuspendareProdusId",
                table: "Mobile",
                column: "SuportSuspendareProdusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Mobile_Produse_SuportSuspendareProdusId",
                table: "Mobile",
                column: "SuportSuspendareProdusId",
                principalTable: "Produse",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mobile_Produse_SuportSuspendareProdusId",
                table: "Mobile");

            migrationBuilder.DropIndex(
                name: "IX_Mobile_SuportSuspendareProdusId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "ReducereHotaMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "SuportiSuspendarePerCorp",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "SuportSuspendareProdusId",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "EsteHota",
                table: "CorpuriProiect");

            migrationBuilder.DropColumn(
                name: "InaltimeMontareMm",
                table: "CorpuriProiect");
        }
    }
}
