using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaFlota.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCierreParcialOrdenCompra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCierreParcial",
                table: "OrdenesCompra",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoCierreParcial",
                table: "OrdenesCompra",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "UsuarioCierreParcialId",
                table: "OrdenesCompra",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesCompra_UsuarioCierreParcialId",
                table: "OrdenesCompra",
                column: "UsuarioCierreParcialId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesCompra_Usuarios_UsuarioCierreParcialId",
                table: "OrdenesCompra",
                column: "UsuarioCierreParcialId",
                principalTable: "Usuarios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesCompra_Usuarios_UsuarioCierreParcialId",
                table: "OrdenesCompra");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesCompra_UsuarioCierreParcialId",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "FechaCierreParcial",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "MotivoCierreParcial",
                table: "OrdenesCompra");

            migrationBuilder.DropColumn(
                name: "UsuarioCierreParcialId",
                table: "OrdenesCompra");
        }
    }
}
