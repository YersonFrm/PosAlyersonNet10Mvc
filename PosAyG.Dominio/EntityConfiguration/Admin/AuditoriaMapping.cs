using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Admin;

public class AuditoriaMapping : IEntityTypeConfiguration<Auditoria>
{
    public void Configure(EntityTypeBuilder<Auditoria> builder)
    {
        builder.ToTable("auditoria");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.UsuarioId).HasColumnName("usuario_id").IsRequired();
        builder.Property(x => x.NombreUsuario).HasColumnName("nombre_usuario").HasColumnType("varchar(150)").IsRequired();
        builder.Property(x => x.Accion).HasColumnName("accion").HasColumnType("varchar(20)").IsRequired();
        builder.Property(x => x.Entidad).HasColumnName("entidad").HasColumnType("varchar(100)").IsRequired();
        builder.Property(x => x.EntidadId).HasColumnName("entidad_id").HasColumnType("varchar(50)").IsRequired(false);
        builder.Property(x => x.ValoresAntes).HasColumnName("valores_antes").HasColumnType("longtext").IsRequired(false);
        builder.Property(x => x.ValoresDespues).HasColumnName("valores_despues").HasColumnType("longtext").IsRequired(false);
        builder.Property(x => x.Fecha).HasColumnName("fecha").IsRequired();
        builder.Property(x => x.IpAddress).HasColumnName("ip_address").HasColumnType("varchar(45)").IsRequired(false);

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false); // ← opcional, para no bloquear el Global Query Filter de nada relacionado
    }
}