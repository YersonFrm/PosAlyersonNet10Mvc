using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class campoEsPrinicpal_ProductoImagen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "es_principal",
                table: "producto_imagenes",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(@"
                UPDATE producto_imagenes p
                INNER JOIN (SELECT producto_id, MIN(orden) AS min_orden
                            FROM producto_imagenes GROUP BY producto_id) m
                   ON m.producto_id = p.producto_id AND m.min_orden = p.orden
                SET p.es_principal = 1;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "es_principal",
                table: "producto_imagenes");
        }
    }
}
