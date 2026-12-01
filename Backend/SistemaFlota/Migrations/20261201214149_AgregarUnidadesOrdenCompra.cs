using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFlota.Migrations
{
    /// <inheritdoc />
    public partial class AgregarUnidadesOrdenCompra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CantidadUnidades",
                table: "OrdenesCompraDetalle",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CostoUnidad",
                table: "OrdenesCompraDetalle",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "UnidadMedida",
                table: "OrdenesCompraDetalle",
                type: "varchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "KG")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalUnidades",
                table: "OrdenesCompra",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CantidadUnidades",
                table: "OrdenesCompraDetalle");

            migrationBuilder.DropColumn(
                name: "CostoUnidad",
                table: "OrdenesCompraDetalle");

            migrationBuilder.DropColumn(
                name: "UnidadMedida",
                table: "OrdenesCompraDetalle");

            migrationBuilder.DropColumn(
                name: "TotalUnidades",
                table: "OrdenesCompra");
        }
    }
}
