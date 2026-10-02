using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PuntodeVentaAlyersonMVCNetCore10.Migrations
{
    /// <inheritdoc />
    public partial class NUEVOCAMPOENCAJAS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.AddColumn<Guid>(
                name: "sucursal_id",
                table: "cajas",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "RoleId",
                value: new Guid("ad9fd77e-460f-4e8d-8fc2-6cb5e430de31"));

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2,
                column: "RoleId",
                value: new Guid("ad9fd77e-460f-4e8d-8fc2-6cb5e430de31"));

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3,
                column: "RoleId",
                value: new Guid("ad9fd77e-460f-4e8d-8fc2-6cb5e430de31"));

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4,
                column: "RoleId",
                value: new Guid("ad9fd77e-460f-4e8d-8fc2-6cb5e430de31"));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Estado", "Name", "NormalizedName" },
                values: new object[] { new Guid("ad9fd77e-460f-4e8d-8fc2-6cb5e430de31"), "5462fc09-e81e-42c4-ac90-8dab6a617cb8", true, "Admin", "ADMIN" });

            migrationBuilder.UpdateData(
                table: "AspNetUserClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "UserId",
                value: new Guid("784ae33c-be96-4415-8976-170f48d42ebc"));

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "creado_en", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "nombre", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RolesId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("784ae33c-be96-4415-8976-170f48d42ebc"), 0, "c54a0326-fc49-461a-a2aa-9fddddfe14c1", new DateTime(2026, 6, 7, 20, 56, 5, 780, DateTimeKind.Local).AddTicks(7499), null, false, false, null, "Super Administrador", null, "SUPERADMIN", "AQAAAAIAAYagAAAAENdF1g9AllmwQQl+lRdYnQ0Rt1N24OI9We/LaYOw678XygRM/dMBqda6Amh8mp068g==", null, false, null, "514cf8f4-2853-4be8-8be4-d28d21faf1b3", false, "superadmin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("ad9fd77e-460f-4e8d-8fc2-6cb5e430de31"), new Guid("784ae33c-be96-4415-8976-170f48d42ebc") });

            migrationBuilder.CreateIndex(
                name: "IX_cajas_sucursal_id",
                table: "cajas",
                column: "sucursal_id");

            migrationBuilder.AddForeignKey(
                name: "FK_cajas_sucursales_sucursal_id",
                table: "cajas",
                column: "sucursal_id",
                principalTable: "sucursales",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cajas_sucursales_sucursal_id",
                table: "cajas");

            migrationBuilder.DropIndex(
                name: "IX_cajas_sucursal_id",
                table: "cajas");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("ad9fd77e-460f-4e8d-8fc2-6cb5e430de31"), new Guid("784ae33c-be96-4415-8976-170f48d42ebc") });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: new Guid("ad9fd77e-460f-4e8d-8fc2-6cb5e430de31"));

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("784ae33c-be96-4415-8976-170f48d42ebc"));

            migrationBuilder.DropColumn(
                name: "sucursal_id",
                table: "cajas");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "RoleId",
                value: new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"));

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2,
                column: "RoleId",
                value: new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"));

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3,
                column: "RoleId",
                value: new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"));

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4,
                column: "RoleId",
                value: new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"));

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Estado", "Name", "NormalizedName" },
                values: new object[] { new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"), "c83253d4-38a5-4e08-84b7-e724791365e5", true, "Admin", "ADMIN" });

            migrationBuilder.UpdateData(
                table: "AspNetUserClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "UserId",
                value: new Guid("29c9f3fc-83f6-4e3b-ae32-9314e548d09c"));

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "creado_en", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "nombre", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "RolesId", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("29c9f3fc-83f6-4e3b-ae32-9314e548d09c"), 0, "00991d8b-3af0-43a8-9d3f-764eedffc079", new DateTime(2026, 6, 4, 23, 45, 39, 810, DateTimeKind.Local).AddTicks(970), null, false, false, null, "Super Administrador", null, "SUPERADMIN", "AQAAAAIAAYagAAAAEPzd7GS6sFHJD/mWFfGbStyorFKvngqGUHwH2BQgGUjvBAUCUeq4YiSVUZvMjw0Icg==", null, false, null, "e032fed3-787a-4abe-bfaf-0cf36963b292", false, "superadmin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("5cbd47cb-cf47-4d31-839b-918c921fb8f4"), new Guid("29c9f3fc-83f6-4e3b-ae32-9314e548d09c") });
        }
    }
}
