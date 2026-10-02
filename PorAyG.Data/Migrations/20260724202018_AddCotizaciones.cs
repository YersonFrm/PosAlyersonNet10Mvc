using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class AddCotizaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateTable(
                name: "cotizaciones",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    folio = table.Column<string>(type: "varchar(30)", nullable: false),
                    cliente_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    vendedor_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    sucursal_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    descuento = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    impuesto = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    condiciones_pago = table.Column<string>(type: "varchar(300)", nullable: true),
                    notas = table.Column<string>(type: "varchar(500)", nullable: true),
                    fecha_emision = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    fecha_vencimiento = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    estado = table.Column<string>(type: "longtext", nullable: false),
                    venta_id = table.Column<Guid>(type: "char(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cotizaciones", x => x.id);
                    table.ForeignKey(
                        name: "FK_cotizaciones_AspNetUsers_vendedor_id",
                        column: x => x.vendedor_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cotizaciones_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cotizaciones_sucursales_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cotizaciones_ventas_venta_id",
                        column: x => x.venta_id,
                        principalTable: "ventas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detalle_cotizaciones",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    cotizacion_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    producto_sucursal_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    producto_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    nombre_producto = table.Column<string>(type: "varchar(200)", nullable: false),
                    cantidad = table.Column<int>(type: "int", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    descuento_linea = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    itbis = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    monto_itbis = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_cotizaciones", x => x.id);
                    table.ForeignKey(
                        name: "FK_detalle_cotizaciones_cotizaciones_cotizacion_id",
                        column: x => x.cotizacion_id,
                        principalTable: "cotizaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detalle_cotizaciones_producto_sucursales_producto_sucursal_id",
                        column: x => x.producto_sucursal_id,
                        principalTable: "producto_sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_cotizaciones_cliente_id",
                table: "cotizaciones",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "IX_cotizaciones_sucursal_id",
                table: "cotizaciones",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "IX_cotizaciones_vendedor_id",
                table: "cotizaciones",
                column: "vendedor_id");

            migrationBuilder.CreateIndex(
                name: "IX_cotizaciones_venta_id",
                table: "cotizaciones",
                column: "venta_id");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_cotizaciones_cotizacion_id",
                table: "detalle_cotizaciones",
                column: "cotizacion_id");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_cotizaciones_producto_sucursal_id",
                table: "detalle_cotizaciones",
                column: "producto_sucursal_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "detalle_cotizaciones");

            migrationBuilder.DropTable(
                name: "cotizaciones");

        }
    }
}
