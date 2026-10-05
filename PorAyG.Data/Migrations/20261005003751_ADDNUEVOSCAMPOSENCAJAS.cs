using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class ADDNUEVOSCAMPOSENCAJAS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CerradoPorUsuarioId",
                table: "CortesCajas",
                type: "char(36)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoCierreAjeno",
                table: "CortesCajas",
                type: "longtext",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CortesCajas_CerradoPorUsuarioId",
                table: "CortesCajas",
                column: "CerradoPorUsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_CortesCajas_AspNetUsers_CerradoPorUsuarioId",
                table: "CortesCajas",
                column: "CerradoPorUsuarioId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CortesCajas_AspNetUsers_CerradoPorUsuarioId",
                table: "CortesCajas");

            migrationBuilder.DropIndex(
                name: "IX_CortesCajas_CerradoPorUsuarioId",
                table: "CortesCajas");

            migrationBuilder.DropColumn(
                name: "CerradoPorUsuarioId",
                table: "CortesCajas");

            migrationBuilder.DropColumn(
                name: "MotivoCierreAjeno",
                table: "CortesCajas");
        }
    }
}
