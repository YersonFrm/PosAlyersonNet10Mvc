using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Admin;
public class RolesMapping : IEntityTypeConfiguration<Roles>
{
    public void Configure(EntityTypeBuilder<Roles> builder)
    {
        // Identity ya configura la tabla AspNetRoles con Id y Name.
        // Aquí solo mapeamos las propiedades extendidas.

        // Relationships
        //builder.HasMany(x => x.Usuarios)
        //    .WithOne(x => x.Rol)
        //    .HasForeignKey(x => x.RolId)
        //    .OnDelete(DeleteBehavior.Restrict);
    }
}