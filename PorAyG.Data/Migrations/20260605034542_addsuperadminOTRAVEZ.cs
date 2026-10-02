using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class addsuperadminOTRAVEZ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Estado", "Name", "NormalizedName" },
                values: new object[] { new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"), "c83253d4-38a5-4e08-84b7-e724791365e5", true, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "creado_en", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "nombre", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RolesId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("29c9f3fc-83f6-4e3b-ae32-9314e548d09c"), 0, "00991d8b-3af0-43a8-9d3f-764eedffc079", new DateTime(2026, 6, 4, 23, 45, 39, 810, DateTimeKind.Local).AddTicks(970), null, false, false, null, "Super Administrador", null, "SUPERADMIN", "AQAAAAIAAYagAAAAEPzd7GS6sFHJD/mWFfGbStyorFKvngqGUHwH2BQgGUjvBAUCUeq4YiSVUZvMjw0Icg==", null, false, null, "e032fed3-787a-4abe-bfaf-0cf36963b292", false, "superadmin" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "Discriminator", "RoleId" },
                values: new object[,]
                {
                    { 1, "RolesController", "Roles_ver", "IdentityRoleClaim<Guid>", new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4") },
                    { 2, "RolesController", "Roles_crear", "IdentityRoleClaim<Guid>", new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4") },
                    { 3, "RolesController", "Roles_editar", "IdentityRoleClaim<Guid>", new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4") },
                    { 4, "RolesController", "Roles_desactivar", "IdentityRoleClaim<Guid>", new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4") }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "UserId" },
                values: new object[] { 1, "superadministrador", "super_admin_control_total", new Guid("29c9f3fc-83f6-4e3b-ae32-9314e548d09c") });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"), new Guid("29c9f3fc-83f6-4e3b-ae32-9314e548d09c") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                keyValues: new object[] { new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"), new Guid("29c9f3fc-83f6-4e3b-ae32-9314e548d09c") });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"));

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("29c9f3fc-83f6-4e3b-ae32-9314e548d09c"));
        }
    }
}
