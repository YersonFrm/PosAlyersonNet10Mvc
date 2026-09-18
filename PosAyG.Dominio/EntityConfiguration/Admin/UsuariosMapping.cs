using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Admin;

public class UsuarioMapping : IEntityTypeConfiguration<Usuarios>
{
    public void Configure(EntityTypeBuilder<Usuarios> builder)
    {
        builder.ToTable("AspNetUsers");

        builder.Property(u => u.Id)
            .HasColumnType("char(36)");

        // ← Tus propiedades custom
        builder.Property(u => u.NombreCompleto)
            .HasColumnName("nombre")
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder.Property(u => u.CreadoEn)
            .HasColumnName("creado_en")
            .HasColumnType("datetime(6)")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        builder.Property(u => u.PasswordHash)
            .HasColumnType("varchar(512)");

        builder.Property(u => u.SecurityStamp)
            .HasColumnType("varchar(256)");

        builder.Property(u => u.ConcurrencyStamp)
            .HasColumnType("varchar(256)");

        builder.Property(u => u.PhoneNumber)
            .HasColumnType("varchar(50)");

        builder
            .HasMany(u => u.Roles)
            .WithMany(r => r.Usuarios)
            .UsingEntity<IdentityUserRole<Guid>>(
                j => j.HasOne<Roles>().WithMany().HasForeignKey(ur => ur.RoleId),
                j => j.HasOne<Usuarios>().WithMany().HasForeignKey(ur => ur.UserId)
            );
    }
}
