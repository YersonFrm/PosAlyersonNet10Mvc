using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class ADDAUDITORIA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "auditoria",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    usuario_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    nombre_usuario = table.Column<string>(type: "varchar(150)", nullable: false),
                    accion = table.Column<string>(type: "varchar(20)", nullable: false),
                    entidad = table.Column<string>(type: "varchar(100)", nullable: false),
                    entidad_id = table.Column<string>(type: "varchar(50)", nullable: true),
                    valores_antes = table.Column<string>(type: "longtext", nullable: true),
                    valores_despues = table.Column<string>(type: "longtext", nullable: true),
                    fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ip_address = table.Column<string>(type: "varchar(45)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auditoria", x => x.id);
                    table.ForeignKey(
                        name: "FK_auditoria_AspNetUsers_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_auditoria_usuario_id",
                table: "auditoria",
                column: "usuario_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auditoria");
        }
    }
}
