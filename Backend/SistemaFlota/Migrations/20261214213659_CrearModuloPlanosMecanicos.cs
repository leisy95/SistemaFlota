using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFlota.Migrations
{
    /// <inheritdoc />
    public partial class CrearModuloPlanosMecanicos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Perforadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Tipo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Ancho = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    Alto = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    SeparacionMicro = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    Orientacion = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perforadores", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlanosMecanicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Referencia = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Medida = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CantidadPerforaciones = table.Column<int>(type: "int", nullable: false),
                    Diametro = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Observaciones = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Estado = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Version = table.Column<int>(type: "int", nullable: false),
                    PlanoMecanicoAnteriorId = table.Column<int>(type: "int", nullable: true),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UsuarioCreacionId = table.Column<int>(type: "int", nullable: false),
                    UsuarioActualizacionId = table.Column<int>(type: "int", nullable: true),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    UsuarioLiberacionId = table.Column<int>(type: "int", nullable: true),
                    FechaLiberacion = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanosMecanicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicos_PlanosMecanicos_PlanoMecanicoAnteriorId",
                        column: x => x.PlanoMecanicoAnteriorId,
                        principalTable: "PlanosMecanicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicos_Usuarios_UsuarioActualizacionId",
                        column: x => x.UsuarioActualizacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicos_Usuarios_UsuarioCreacionId",
                        column: x => x.UsuarioCreacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicos_Usuarios_UsuarioLiberacionId",
                        column: x => x.UsuarioLiberacionId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlanosMecanicosArchivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PlanoMecanicoId = table.Column<int>(type: "int", nullable: false),
                    TipoArchivo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NombreOriginal = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NombreArchivo = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RutaArchivo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Extension = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TamanoBytes = table.Column<long>(type: "bigint", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanosMecanicosArchivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicosArchivos_PlanosMecanicos_PlanoMecanicoId",
                        column: x => x.PlanoMecanicoId,
                        principalTable: "PlanosMecanicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlanosMecanicosClientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PlanoMecanicoId = table.Column<int>(type: "int", nullable: false),
                    Cliente = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Activo = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanosMecanicosClientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicosClientes_PlanosMecanicos_PlanoMecanicoId",
                        column: x => x.PlanoMecanicoId,
                        principalTable: "PlanosMecanicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlanosMecanicosDetalles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PlanoMecanicoId = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AnchoBolsa = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    LargoBolsa = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    FuelleLateral = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    FuelleFondo = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    FuelleSuperior = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    Gancho = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OrientacionGancho = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Asa = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DistanciaAsaBorde = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    Cinta = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UbicacionCinta = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AnchoCinta = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    DistanciaCinta = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    NotasAntesDeMontar = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanosMecanicosDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicosDetalles_PlanosMecanicos_PlanoMecanicoId",
                        column: x => x.PlanoMecanicoId,
                        principalTable: "PlanosMecanicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlanosMecanicosPerforaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PlanoMecanicoDetalleId = table.Column<int>(type: "int", nullable: false),
                    PerforadorId = table.Column<int>(type: "int", nullable: true),
                    Nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Tipo = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    X = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    Y = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    MedirDesdeX = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MedirDesdeY = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DistanciaX = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    DistanciaY = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    Ancho = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    Alto = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    SeparacionMicro = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    Fija = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Orientacion = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FechaCreacion = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanosMecanicosPerforaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicosPerforaciones_Perforadores_PerforadorId",
                        column: x => x.PerforadorId,
                        principalTable: "Perforadores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlanosMecanicosPerforaciones_PlanosMecanicosDetalles_PlanoMe~",
                        column: x => x.PlanoMecanicoDetalleId,
                        principalTable: "PlanosMecanicosDetalles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Perforadores_Nombre",
                table: "Perforadores",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicos_Estado",
                table: "PlanosMecanicos",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicos_PlanoMecanicoAnteriorId",
                table: "PlanosMecanicos",
                column: "PlanoMecanicoAnteriorId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicos_Referencia",
                table: "PlanosMecanicos",
                column: "Referencia");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicos_UsuarioActualizacionId",
                table: "PlanosMecanicos",
                column: "UsuarioActualizacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicos_UsuarioCreacionId",
                table: "PlanosMecanicos",
                column: "UsuarioCreacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicos_UsuarioLiberacionId",
                table: "PlanosMecanicos",
                column: "UsuarioLiberacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicosArchivos_PlanoMecanicoId",
                table: "PlanosMecanicosArchivos",
                column: "PlanoMecanicoId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicosClientes_PlanoMecanicoId",
                table: "PlanosMecanicosClientes",
                column: "PlanoMecanicoId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicosDetalles_PlanoMecanicoId",
                table: "PlanosMecanicosDetalles",
                column: "PlanoMecanicoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicosPerforaciones_PerforadorId",
                table: "PlanosMecanicosPerforaciones",
                column: "PerforadorId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanosMecanicosPerforaciones_PlanoMecanicoDetalleId",
                table: "PlanosMecanicosPerforaciones",
                column: "PlanoMecanicoDetalleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlanosMecanicosArchivos");

            migrationBuilder.DropTable(
                name: "PlanosMecanicosClientes");

            migrationBuilder.DropTable(
                name: "PlanosMecanicosPerforaciones");

            migrationBuilder.DropTable(
                name: "Perforadores");

            migrationBuilder.DropTable(
                name: "PlanosMecanicosDetalles");

            migrationBuilder.DropTable(
                name: "PlanosMecanicos");
        }
    }
}
