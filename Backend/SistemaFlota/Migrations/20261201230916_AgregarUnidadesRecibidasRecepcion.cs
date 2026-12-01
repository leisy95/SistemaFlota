using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFlota.Migrations
{
    /// <inheritdoc />
    public partial class AgregarUnidadesRecibidasRecepcion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "UnidadesRecibidas",
                table: "RecepcionesMercanciaDetalle",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "UnidadMedida",
                table: "Inventarios",
                type: "varchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "KG")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UnidadesRecibidas",
                table: "RecepcionesMercanciaDetalle");

            migrationBuilder.DropColumn(
                name: "UnidadMedida",
                table: "Inventarios");
        }
    }
}
