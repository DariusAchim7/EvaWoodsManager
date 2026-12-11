using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdaugaCorpCuptor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "GolCuptorMm",
                table: "SetariConstructie",
                type: "numeric(6,2)",
                nullable: false,
                defaultValue: 590m);

            migrationBuilder.AddColumn<decimal>(
                name: "LatimeCorpCuptorMm",
                table: "SetariConstructie",
                type: "numeric(6,2)",
                nullable: false,
                defaultValue: 600m);

            migrationBuilder.AddColumn<bool>(
                name: "EsteCuptor",
                table: "CorpuriProiect",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GolCuptorMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "LatimeCorpCuptorMm",
                table: "SetariConstructie");

            migrationBuilder.DropColumn(
                name: "EsteCuptor",
                table: "CorpuriProiect");
        }
    }
}
