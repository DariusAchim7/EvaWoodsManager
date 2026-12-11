using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdaugaPeretiSiMasinaVase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "InaltimeCameraMm",
                table: "Mobile",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LatimeCameraMm",
                table: "Mobile",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LungimeCameraMm",
                table: "Mobile",
                type: "numeric(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Perete",
                table: "CorpuriProiect",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InaltimeCameraMm",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "LatimeCameraMm",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "LungimeCameraMm",
                table: "Mobile");

            migrationBuilder.DropColumn(
                name: "Perete",
                table: "CorpuriProiect");
        }
    }
}
