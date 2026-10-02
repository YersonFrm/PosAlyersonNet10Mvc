using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class NUEVOCAMPOENCLIENTE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetUserClaims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("b9d9a1b5-5f64-4fc5-8933-e8742958fe57"), new Guid("a90c4c14-f432-43d4-bfe5-8dbb688525a5") });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("b9d9a1b5-5f64-4fc5-8933-e8742958fe57"));

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("a90c4c14-f432-43d4-bfe5-8dbb688525a5"));

            migrationBuilder.AddColumn<bool>(
                name: "estado",
                table: "clientes",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "estado",
                table: "clientes");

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
        }
    }
}
