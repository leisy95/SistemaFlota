using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFlota.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablasControlRetal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "inventario_retal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Material = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Densidad = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Color = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TotalEntradasKg = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    TotalSalidasKg = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    StockActualKg = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    StockEnBultos = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventario_retal", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MovimientosRetal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NumeroOrden = table.Column<int>(type: "int", nullable: false),
                    Proceso = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Referencia = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Tipo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Origen = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Densidad = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ColorCodigo = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ColorNombre = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Impreso = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Ancho = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Largo = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Calibre = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Sufijo = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SufijoNombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SufijoReconocido = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    EsPosconsumo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    EsBiodegradable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    EsCompostable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    CantidadKg = table.Column<decimal>(type: "decimal(12,3)", nullable: false),
                    NombreOperario = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Turno = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FechaRegistro = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UsuarioRegistro = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosRetal", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_InventarioRetal_Material_Densidad_Color",
                table: "inventario_retal",
                columns: new[] { "Material", "Densidad", "Color" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosRetal_FechaRegistro",
                table: "MovimientosRetal",
                column: "FechaRegistro");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosRetal_NumeroOrden_Proceso",
                table: "MovimientosRetal",
                columns: new[] { "NumeroOrden", "Proceso" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosRetal_Proceso",
                table: "MovimientosRetal",
                column: "Proceso");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosRetal_Proceso_Fecha",
                table: "MovimientosRetal",
                columns: new[] { "Proceso", "FechaRegistro" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosRetal_Referencia",
                table: "MovimientosRetal",
                column: "Referencia");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inventario_retal");

            migrationBuilder.DropTable(
                name: "MovimientosRetal");
        }
    }
}
