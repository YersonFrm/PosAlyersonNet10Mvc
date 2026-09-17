using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class AlertaMapping : IEntityTypeConfiguration<Alerta>
{
    public void Configure(EntityTypeBuilder<Alerta> builder)
    {
        builder.ToTable("alertas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.Mensaje)
            .HasColumnName("mensaje")
            .HasColumnType("varchar(300)")
            .IsRequired();

        builder.Property(x => x.Icono)
            .HasColumnName("icono")
            .HasColumnType("varchar(100)")
            .IsRequired();

        builder.Property(x => x.Color)
            .HasColumnName("color")
            .HasColumnType("varchar(50)")
            .IsRequired();

        builder.Property(x => x.Url)
            .HasColumnName("url")
            .HasColumnType("varchar(300)")
            .IsRequired(false);

        builder.Property(x => x.Leida)
            .HasColumnName("leida")
            .IsRequired();

        builder.Property(x => x.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .IsRequired();
    }
}