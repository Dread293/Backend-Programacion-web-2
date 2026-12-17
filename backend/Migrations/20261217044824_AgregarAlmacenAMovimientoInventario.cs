using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAlmacenAMovimientoInventario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
migrationBuilder.AddColumn<int>(
                name: "IdAlmacen",
                table: "MovimientosInventario",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosInventario_IdAlmacen",
                table: "MovimientosInventario",
                column: "IdAlmacen");

            migrationBuilder.AddForeignKey(
                name: "FK_MovimientosInventario_Almacenes_IdAlmacen",
                table: "MovimientosInventario",
                column: "IdAlmacen",
                principalTable: "Almacenes",
                principalColumn: "IdAlmacen");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MovimientosInventario_Almacenes_IdAlmacen",
                table: "MovimientosInventario");

            migrationBuilder.DropIndex(
                name: "IX_MovimientosInventario_IdAlmacen",
                table: "MovimientosInventario");

            migrationBuilder.DropColumn(
                name: "IdAlmacen",
                table: "MovimientosInventario");
}
    }
}

