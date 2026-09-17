using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class EntradasMercanciaMapping : IEntityTypeConfiguration<EntradasMercancias>
{
    public void Configure(EntityTypeBuilder<EntradasMercancias> builder)
    {
        builder.ToTable("entradas_mercancia");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.NumeroFactura)
            .HasColumnName("numero_factura")
            .HasColumnType("varchar(50)")
            .IsRequired();

        builder.Property(x => x.Fecha)
            .HasColumnName("fecha")
            .IsRequired();

        builder.Property(x => x.Total)
            .HasColumnName("total")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.Observaciones)
            .HasColumnName("observaciones")
            .HasColumnType("varchar(500)")
            .IsRequired(false);

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en")
            .IsRequired();

        builder.Property(x => x.SucursalId)
            .HasColumnName("sucursal_id")
            .IsRequired();

        builder.HasOne(x => x.Sucursal)
            .WithMany()
            .HasForeignKey(x => x.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Proveedor)
            .WithMany()
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Detalles)
            .WithOne(x => x.Entrada)
            .HasForeignKey(x => x.EntradaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
