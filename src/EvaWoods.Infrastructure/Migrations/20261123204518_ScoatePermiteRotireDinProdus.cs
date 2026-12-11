using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaWoods.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ScoatePermiteRotireDinProdus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rotirea o decide acum fiecare piesă. Piesele existente cu fibră direcționată
            // nu trebuie să înceapă să se rotească (rotirea ar muta fibra pe lățime).
            migrationBuilder.Sql(
                "UPDATE \"Piese\" SET \"PermiteRotire\" = false WHERE \"DirectieFibra\" <> 'Fara';");

            migrationBuilder.DropColumn(
                name: "PermiteRotire",
                table: "Produse");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PermiteRotire",
                table: "Produse",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
