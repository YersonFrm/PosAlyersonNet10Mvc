using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class CorregirRelacionDescuentos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_descuentos_producto_sucursales_ProductoSucursalesId",
                table: "descuentos");

            migrationBuilder.DropIndex(
                name: "IX_descuentos_ProductoSucursalesId",
                table: "descuentos");

            migrationBuilder.DropColumn(
                name: "ProductoSucursalesId",
                table: "descuentos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ProductoSucursalesId",
                table: "descuentos",
                type: "char(36)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_descuentos_ProductoSucursalesId",
                table: "descuentos",
                column: "ProductoSucursalesId");

            migrationBuilder.AddForeignKey(
                name: "FK_descuentos_producto_sucursales_ProductoSucursalesId",
                table: "descuentos",
                column: "ProductoSucursalesId",
                principalTable: "producto_sucursales",
                principalColumn: "id");
        }
    }
}
