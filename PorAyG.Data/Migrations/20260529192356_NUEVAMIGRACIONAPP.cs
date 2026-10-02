using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class NUEVAMIGRACIONAPP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "alertas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    tipo = table.Column<string>(type: "longtext", nullable: false),
                    mensaje = table.Column<string>(type: "varchar(300)", nullable: false),
                    icono = table.Column<string>(type: "varchar(100)", nullable: false),
                    color = table.Column<string>(type: "varchar(50)", nullable: false),
                    url = table.Column<string>(type: "varchar(300)", nullable: true),
                    leida = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alertas", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    Estado = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", nullable: false),
                    padre_id = table.Column<Guid>(type: "char(36)", nullable: true),
                    icono = table.Column<string>(type: "varchar(100)", nullable: true),
                    Estado = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                    table.ForeignKey(
                        name: "FK_categorias_categorias_padre_id",
                        column: x => x.padre_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    nombre = table.Column<string>(type: "varchar(200)", nullable: false),
                    telefono = table.Column<string>(type: "varchar(20)", nullable: false),
                    email = table.Column<string>(type: "varchar(200)", nullable: true),
                    rnc_cedula = table.Column<string>(type: "varchar(20)", nullable: false),
                    limite_credito = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    saldo_deuda = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    puntos = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    creado_en = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "proveedores",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    razon_social = table.Column<string>(type: "varchar(200)", nullable: false),
                    rnc = table.Column<string>(type: "varchar(20)", nullable: false),
                    telefono = table.Column<string>(type: "varchar(20)", nullable: false),
                    email = table.Column<string>(type: "varchar(200)", nullable: true),
                    condiciones_pago = table.Column<string>(type: "longtext", nullable: true),
                    estado = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proveedores", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "sucursales",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    nombre = table.Column<string>(type: "varchar(150)", nullable: false),
                    rnc = table.Column<string>(type: "varchar(20)", nullable: false),
                    direccion = table.Column<string>(type: "varchar(300)", nullable: false),
                    telefono = table.Column<string>(type: "varchar(15)", nullable: false),
                    email = table.Column<string>(type: "varchar(100)", nullable: true),
                    slogan = table.Column<string>(type: "varchar(200)", nullable: true),
                    logo = table.Column<byte[]>(type: "longblob", nullable: true),
                    cobrar_itbis = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    porcentaje_itbis = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 18m),
                    es_principal = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    estado = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    creado_en = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    actualizado_en = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sucursales", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true),
                    Discriminator = table.Column<string>(type: "varchar(34)", maxLength: 34, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    nombre = table.Column<string>(type: "varchar(150)", nullable: false),
                    creado_en = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    RolesId = table.Column<Guid>(type: "char(36)", nullable: true),
                    UserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(512)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "varchar(256)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "varchar(256)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "varchar(50)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_AspNetRoles_RolesId",
                        column: x => x.RolesId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "productos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    codigo_barras = table.Column<string>(type: "varchar(100)", nullable: false),
                    codigo_barras_imagen = table.Column<byte[]>(type: "longblob", nullable: false),
                    nombre = table.Column<string>(type: "varchar(200)", nullable: false),
                    categoria_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    proveedor_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    precio_compra = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    precio_venta = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    itbis = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0m),
                    unidad_medida = table.Column<string>(type: "varchar(20)", nullable: true, defaultValue: "Unidad"),
                    estado = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_productos", x => x.id);
                    table.ForeignKey(
                        name: "FK_productos_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_productos_proveedores_proveedor_id",
                        column: x => x.proveedor_id,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false),
                    ProviderKey = table.Column<string>(type: "varchar(255)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "longtext", nullable: true),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false),
                    RoleId = table.Column<Guid>(type: "char(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false),
                    LoginProvider = table.Column<string>(type: "varchar(255)", nullable: false),
                    Name = table.Column<string>(type: "varchar(255)", nullable: false),
                    Value = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cajas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    nombre = table.Column<string>(type: "varchar(100)", nullable: false),
                    usuario_id = table.Column<Guid>(type: "char(36)", nullable: true),
                    fondo_apertura = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    estado = table.Column<string>(type: "varchar(20)", nullable: false),
                    apertura = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    cierre = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cajas", x => x.id);
                    table.ForeignKey(
                        name: "FK_cajas_AspNetUsers_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "entradas_mercancia",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ProveedorId = table.Column<Guid>(type: "char(36)", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "char(36)", nullable: false),
                    numero_factura = table.Column<string>(type: "varchar(50)", nullable: false),
                    fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    estado = table.Column<string>(type: "longtext", nullable: false),
                    observaciones = table.Column<string>(type: "varchar(500)", nullable: true),
                    creado_en = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    sucursal_id = table.Column<Guid>(type: "char(36)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_entradas_mercancia", x => x.id);
                    table.ForeignKey(
                        name: "FK_entradas_mercancia_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_entradas_mercancia_proveedores_ProveedorId",
                        column: x => x.ProveedorId,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_entradas_mercancia_sucursales_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "movimientos_inventario",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    producto_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    SucursalId = table.Column<Guid>(type: "char(36)", nullable: false),
                    usuario_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    tipo = table.Column<string>(type: "varchar(30)", nullable: false),
                    cantidad = table.Column<int>(type: "int", nullable: false),
                    motivo = table.Column<string>(type: "longtext", nullable: false),
                    fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos_inventario", x => x.id);
                    table.ForeignKey(
                        name: "FK_movimientos_inventario_AspNetUsers_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimientos_inventario_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimientos_inventario_sucursales_SucursalId",
                        column: x => x.SucursalId,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "producto_sucursales",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ProductoId = table.Column<Guid>(type: "char(36)", nullable: false),
                    SucursalId = table.Column<Guid>(type: "char(36)", nullable: false),
                    stock_actual = table.Column<int>(type: "int", nullable: false),
                    stock_minimo = table.Column<int>(type: "int", nullable: false),
                    estado = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_producto_sucursales", x => x.id);
                    table.ForeignKey(
                        name: "FK_producto_sucursales_productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_producto_sucursales_sucursales_SucursalId",
                        column: x => x.SucursalId,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "cortes_caja",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    caja_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    usuario_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    fondo_apertura = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    total_ventas = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    total_entradas = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    total_salidas = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    efectivo_esperado = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    efectivo_contado = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    diferencia = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    observaciones = table.Column<string>(type: "varchar(500)", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "movimientos_caja",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    caja_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    usuario_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    tipo = table.Column<string>(type: "varchar(20)", nullable: false),
                    monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    concepto = table.Column<string>(type: "varchar(255)", nullable: false),
                    fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_movimientos_caja", x => x.id);
                    table.ForeignKey(
                        name: "FK_movimientos_caja_AspNetUsers_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimientos_caja_cajas_caja_id",
                        column: x => x.caja_id,
                        principalTable: "cajas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ventas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    folio = table.Column<string>(type: "varchar(50)", nullable: false),
                    caja_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    cajero_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    cliente_id = table.Column<Guid>(type: "char(36)", nullable: true),
                    SucursalId = table.Column<Guid>(type: "char(36)", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    descuento = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    impuestos = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    metodo_pago = table.Column<string>(type: "varchar(30)", nullable: false),
                    estado = table.Column<string>(type: "varchar(20)", nullable: false),
                    monto_efectivo = table.Column<decimal>(type: "decimal(10,2)", nullable: false, defaultValue: 0m),
                    monto_tarjeta = table.Column<decimal>(type: "decimal(10,2)", nullable: false, defaultValue: 0m),
                    fecha = table.Column<DateTime>(type: "datetime(6)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP(6)"),
                    motivo = table.Column<string>(type: "varchar(500)", nullable: true),
                    ncf = table.Column<string>(type: "varchar(19)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ventas", x => x.id);
                    table.ForeignKey(
                        name: "FK_ventas_AspNetUsers_cajero_id",
                        column: x => x.cajero_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ventas_cajas_caja_id",
                        column: x => x.caja_id,
                        principalTable: "cajas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ventas_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "clientes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ventas_sucursales_SucursalId",
                        column: x => x.SucursalId,
                        principalTable: "sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detalle_entrada_mercancia",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    EntradaId = table.Column<Guid>(type: "char(36)", nullable: false),
                    ProductoId = table.Column<Guid>(type: "char(36)", nullable: false),
                    cantidad = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    costo_unitario = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_entrada_mercancia", x => x.id);
                    table.ForeignKey(
                        name: "FK_detalle_entrada_mercancia_entradas_mercancia_EntradaId",
                        column: x => x.EntradaId,
                        principalTable: "entradas_mercancia",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_detalle_entrada_mercancia_productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "descuentos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    ProductoSucursalId = table.Column<Guid>(type: "char(36)", nullable: false),
                    tipo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    valor = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    precio_con_descuento = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    fecha_expiracion = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    estado = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    creado_en = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ProductoSucursalesId = table.Column<Guid>(type: "char(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_descuentos", x => x.id);
                    table.ForeignKey(
                        name: "FK_descuentos_producto_sucursales_ProductoSucursalId",
                        column: x => x.ProductoSucursalId,
                        principalTable: "producto_sucursales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_descuentos_producto_sucursales_ProductoSucursalesId",
                        column: x => x.ProductoSucursalesId,
                        principalTable: "producto_sucursales",
                        principalColumn: "id");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "detalle_ventas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "char(36)", nullable: false),
                    venta_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    producto_id = table.Column<Guid>(type: "char(36)", nullable: false),
                    cantidad = table.Column<int>(type: "int", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    descuento_linea = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    itbis = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0m),
                    monto_itbis = table.Column<decimal>(type: "decimal(10,2)", nullable: false, defaultValue: 0m),
                    subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_detalle_ventas", x => x.id);
                    table.ForeignKey(
                        name: "FK_detalle_ventas_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "productos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_detalle_ventas_ventas_venta_id",
                        column: x => x.venta_id,
                        principalTable: "ventas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Estado", "Name", "NormalizedName" },
                values: new object[] { new Guid("b9d9a1b5-5f64-4fc5-8933-e8742958fe57"), "6a65e043-f714-4f30-b0c9-60130724ac93", true, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "creado_en", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "nombre", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RolesId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("a90c4c14-f432-43d4-bfe5-8dbb688525a5"), 0, "0682aa78-0b18-4156-963d-e3d96fdcef33", new DateTime(2026, 5, 29, 15, 23, 55, 912, DateTimeKind.Local).AddTicks(6330), null, false, false, null, "Super Administrador", null, "SUPERADMIN", "AQAAAAIAAYagAAAAEL0sMqcPj6zkDvXMBYlCBMgL/xdZIPEnNIB3GqTgM+7ekRBRjOqZveohCbNadgLfbg==", null, false, null, "10fea9a1-ebbc-49f9-ac48-648827f2295d", false, "superadmin" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "Discriminator", "RoleId" },
                values: new object[,]
                {
                    { 1, "RolesController", "Roles_ver", "IdentityRoleClaim<Guid>", new Guid("b9d9a1b5-5f64-4fc5-8933-e8742958fe57") },
                    { 2, "RolesController", "Roles_crear", "IdentityRoleClaim<Guid>", new Guid("b9d9a1b5-5f64-4fc5-8933-e8742958fe57") },
                    { 3, "RolesController", "Roles_editar", "IdentityRoleClaim<Guid>", new Guid("b9d9a1b5-5f64-4fc5-8933-e8742958fe57") },
                    { 4, "RolesController", "Roles_desactivar", "IdentityRoleClaim<Guid>", new Guid("b9d9a1b5-5f64-4fc5-8933-e8742958fe57") }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "UserId" },
                values: new object[] { 1, "superadministrador", "super_admin_control_total", new Guid("a90c4c14-f432-43d4-bfe5-8dbb688525a5") });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("b9d9a1b5-5f64-4fc5-8933-e8742958fe57"), new Guid("a90c4c14-f432-43d4-bfe5-8dbb688525a5") });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RolesId",
                table: "AspNetUsers",
                column: "RolesId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cajas_usuario_id",
                table: "cajas",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_categorias_padre_id",
                table: "categorias",
                column: "padre_id");

            migrationBuilder.CreateIndex(
                name: "IX_clientes_rnc_cedula",
                table: "clientes",
                column: "rnc_cedula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cortes_caja_caja_id",
                table: "cortes_caja",
                column: "caja_id");

            migrationBuilder.CreateIndex(
                name: "IX_cortes_caja_usuario_id",
                table: "cortes_caja",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_descuentos_ProductoSucursalesId",
                table: "descuentos",
                column: "ProductoSucursalesId");

            migrationBuilder.CreateIndex(
                name: "IX_descuentos_ProductoSucursalId_estado",
                table: "descuentos",
                columns: new[] { "ProductoSucursalId", "estado" },
                unique: true,
                filter: "[estado] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_entrada_mercancia_EntradaId",
                table: "detalle_entrada_mercancia",
                column: "EntradaId");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_entrada_mercancia_ProductoId",
                table: "detalle_entrada_mercancia",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_ventas_producto_id",
                table: "detalle_ventas",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "IX_detalle_ventas_venta_id",
                table: "detalle_ventas",
                column: "venta_id");

            migrationBuilder.CreateIndex(
                name: "IX_entradas_mercancia_ProveedorId",
                table: "entradas_mercancia",
                column: "ProveedorId");

            migrationBuilder.CreateIndex(
                name: "IX_entradas_mercancia_sucursal_id",
                table: "entradas_mercancia",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "IX_entradas_mercancia_UsuarioId",
                table: "entradas_mercancia",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_caja_caja_id",
                table: "movimientos_caja",
                column: "caja_id");

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_caja_usuario_id",
                table: "movimientos_caja",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_inventario_producto_id",
                table: "movimientos_inventario",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_inventario_SucursalId",
                table: "movimientos_inventario",
                column: "SucursalId");

            migrationBuilder.CreateIndex(
                name: "IX_movimientos_inventario_usuario_id",
                table: "movimientos_inventario",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_producto_sucursales_ProductoId_SucursalId",
                table: "producto_sucursales",
                columns: new[] { "ProductoId", "SucursalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_producto_sucursales_SucursalId",
                table: "producto_sucursales",
                column: "SucursalId");

            migrationBuilder.CreateIndex(
                name: "IX_productos_categoria_id",
                table: "productos",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "IX_productos_codigo_barras",
                table: "productos",
                column: "codigo_barras",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_productos_proveedor_id",
                table: "productos",
                column: "proveedor_id");

            migrationBuilder.CreateIndex(
                name: "IX_proveedores_rnc",
                table: "proveedores",
                column: "rnc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ventas_caja_id",
                table: "ventas",
                column: "caja_id");

            migrationBuilder.CreateIndex(
                name: "IX_ventas_cajero_id",
                table: "ventas",
                column: "cajero_id");

            migrationBuilder.CreateIndex(
                name: "IX_ventas_cliente_id",
                table: "ventas",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "IX_ventas_folio",
                table: "ventas",
                column: "folio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ventas_SucursalId",
                table: "ventas",
                column: "SucursalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "alertas");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "cortes_caja");

            migrationBuilder.DropTable(
                name: "descuentos");

            migrationBuilder.DropTable(
                name: "detalle_entrada_mercancia");

            migrationBuilder.DropTable(
                name: "detalle_ventas");

            migrationBuilder.DropTable(
                name: "movimientos_caja");

            migrationBuilder.DropTable(
                name: "movimientos_inventario");

            migrationBuilder.DropTable(
                name: "producto_sucursales");

            migrationBuilder.DropTable(
                name: "entradas_mercancia");

            migrationBuilder.DropTable(
                name: "ventas");

            migrationBuilder.DropTable(
                name: "productos");

            migrationBuilder.DropTable(
                name: "cajas");

            migrationBuilder.DropTable(
                name: "clientes");

            migrationBuilder.DropTable(
                name: "sucursales");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "proveedores");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "AspNetRoles");
        }
    }
}
