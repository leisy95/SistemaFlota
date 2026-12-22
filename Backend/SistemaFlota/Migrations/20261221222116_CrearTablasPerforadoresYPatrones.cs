
using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFlota.Migrations
{
    public partial class CrearTablasPerforadoresYPatrones : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. DISTRIBUCIONES PERFORADORES
            migrationBuilder.CreateTable(
                name: "DistribucionesPerforadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),

                    Nombre = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    Descripcion = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    AnchoReferencia = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),

                    LargoReferencia = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),

                    Activa = table.Column<bool>(type: "tinyint(1)", nullable: false),

                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistribucionesPerforadores", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // 2. DISTRIBUCIONES PERFORADORES DETALLES
            migrationBuilder.CreateTable(
                name: "DistribucionesPerforadoresDetalles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),

                    DistribucionPerforadoresId = table.Column<int>(type: "int", nullable: false),

                    PerforadorId = table.Column<int>(type: "int", nullable: true),

                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    Tipo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    PosicionX = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: false),

                    PosicionY = table.Column<decimal>(type: "decimal(12,6)", precision: 12, scale: 6, nullable: false),

                    Ancho = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),

                    Alto = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),

                    SeparacionMicro = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),

                    MedirDesdeX = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    MedirDesdeY = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    DistanciaX = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),

                    DistanciaY = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),

                    Fija = table.Column<bool>(type: "tinyint(1)", nullable: false),

                    Orientacion = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DistribucionesPerforadoresDetalles", x => x.Id);

                    table.ForeignKey(
                        name: "FK_DistribucionesPerforadoresDetalles_DistribucionesPerforadores_DistribucionPerforadoresId",
                        column: x => x.DistribucionPerforadoresId,
                        principalTable: "DistribucionesPerforadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    table.ForeignKey(
                        name: "FK_DistribucionesPerforadoresDetalles_Perforadores_PerforadorId",
                        column: x => x.PerforadorId,
                        principalTable: "Perforadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // 3. PATRONES DE PLANOS MECANICOS
            migrationBuilder.CreateTable(
                name: "PlanosMecanicosPatrones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),

                    PlanoMecanicoDetalleId = table.Column<int>(type: "int", nullable: false),

                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    Tipo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    Modo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    ConfiguracionJson = table.Column<string>(type: "json", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),

                    Orden = table.Column<int>(type: "int", nullable: false),

                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false),

                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanosMecanicosPatrones", x => x.Id);

                    table.ForeignKey(
                        name: "FK_PlanosMecanicosPatrones_PlanosMecanicosDetalles_PlanoMecanicoDetalleId",
                        column: x => x.PlanoMecanicoDetalleId,
                        principalTable: "PlanosMecanicosDetalles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // INDICES
            migrationBuilder.CreateIndex(
                name: "IX_DistribucionesPerforadores_Nombre",
                table: "DistribucionesPerforadores",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_DistribucionesPerforadoresDetalles_DistribucionPerforadoresId",
                table: "DistribucionesPerforadoresDetalles",
                column: "DistribucionPerforadoresId");

            migrationBuilder.CreateIndex(
                name: "IX_DistribucionesPerforadoresDetalles_PerforadorId",
                table: "DistribucionesPerforadoresDetalles",
                column: "PerforadorId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicosPatrones_PlanoMecanicoDetalleId",
                table: "PlanosMecanicosPatrones",
                column: "PlanoMecanicoDetalleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DistribucionesPerforadoresDetalles");

            migrationBuilder.DropTable(
                name: "PlanosMecanicosPatrones");

            migrationBuilder.DropTable(
                name: "DistribucionesPerforadores");
        }
    }
}