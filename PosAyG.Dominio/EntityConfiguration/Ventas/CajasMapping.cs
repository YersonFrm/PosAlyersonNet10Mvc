using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Ventas;

public class CajasMapping : IEntityTypeConfiguration<Caja>
{
    public void Configure(EntityTypeBuilder<Caja> builder)
    {
        builder.ToTable("cajas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasColumnType("varchar(100)")
            .IsRequired();

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id")
            .HasColumnType("char(36)");

        builder.Property(x => x.FondoApertura)
            .HasColumnName("fondo_apertura")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.Apertura)
            .HasColumnName("apertura");

        builder.Property(x => x.Cierre)
            .HasColumnName("cierre");

        // Relationships
        builder.HasOne(x => x.Usuario)
            .WithMany(x => x.Cajas)
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Ventas)
            .WithOne(x => x.Caja)
            .HasForeignKey(x => x.CajaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.SucursalId)
            .HasColumnName("sucursal_id")
            .IsRequired();

        builder.HasOne(x => x.Sucursal)
            .WithMany()
            .HasForeignKey(x => x.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}
