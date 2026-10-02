using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class NUEVOCAMPOIMAGENESPRODUCTOS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RolesId",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "cortes_caja");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_RolesId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RolesId",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "descripcion",
                table: "productos",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CortesCajas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    CajaId = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "char(36)", nullable: false),
                    FondoApertura = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalVentas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalEntradas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalSalidas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EfectivoEsperado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EfectivoContado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Diferencia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Observaciones = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CortesCajas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CortesCajas_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CortesCajas_cajas_CajaId",
                        column: x => x.CajaId,
                        principalTable: "cajas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "producto_imagenes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    producto_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ruta_relativa = table.Column<string>(type: "varchar(300)", nullable: false),
                    orden = table.Column<int>(type: "int", nullable: false),
                    creado_en = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_producto_imagenes", x => x.id);
                    table.ForeignKey(
                        name: "FK_producto_imagenes_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CortesCajas_CajaId",
                table: "CortesCajas",
                column: "CajaId");

            migrationBuilder.CreateIndex(
                name: "IX_CortesCajas_UsuarioId",
                table: "CortesCajas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_producto_imagenes_producto_id",
                table: "producto_imagenes",
                column: "producto_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CortesCajas");

            migrationBuilder.DropTable(
                name: "producto_imagenes");

            migrationBuilder.DropColumn(
                name: "descripcion",
                table: "productos");

            migrationBuilder.AddColumn<Guid>(
                name: "RolesId",
                table: "AspNetUsers",
                type: "char(36)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "cortes_caja",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    caja_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    usuario_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    diferencia = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    efectivo_contado = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    efectivo_esperado = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    fondo_apertura = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    observaciones = table.Column<string>(type: "varchar(500)", nullable: true),
                    total_entradas = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    total_salidas = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    total_ventas = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cortes_caja", x => x.id);
                    table.ForeignKey(
                        name: "FK_cortes_caja_AspNetUsers_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cortes_caja_cajas_caja_id",
                        column: x => x.caja_id,
                        principalTable: "cajas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RolesId",
                table: "AspNetUsers",
                column: "RolesId");

            migrationBuilder.CreateIndex(
                name: "IX_cortes_caja_caja_id",
                table: "cortes_caja",
                column: "caja_id");

            migrationBuilder.CreateIndex(
                name: "IX_cortes_caja_usuario_id",
                table: "cortes_caja",
                column: "usuario_id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetRoles_RolesId",
                table: "AspNetUsers",
                column: "RolesId",
                principalTable: "AspNetRoles",
                principalColumn: "Id");
        }
    }
}
