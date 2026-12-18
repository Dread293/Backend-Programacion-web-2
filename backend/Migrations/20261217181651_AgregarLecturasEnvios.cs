using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AgregarLecturasEnvios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LecturasEnvios",
                columns: table => new
                {
                    IdEnvio = table.Column<int>(type: "integer", nullable: false),
                    IdUsuario = table.Column<int>(type: "integer", nullable: false),
                    FechaLectura = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LecturasEnvios", x => new { x.IdEnvio, x.IdUsuario });
                    table.ForeignKey(
                        name: "FK_LecturasEnvios_EnviosComunicacion_IdEnvio",
                        column: x => x.IdEnvio,
                        principalTable: "EnviosComunicacion",
                        principalColumn: "IdEnvio");
                    table.ForeignKey(
                        name: "FK_LecturasEnvios_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuarios",
                        principalColumn: "UsuarioId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LecturasEnvios_IdUsuario",
                table: "LecturasEnvios",
                column: "IdUsuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LecturasEnvios");
        }
    }
}
