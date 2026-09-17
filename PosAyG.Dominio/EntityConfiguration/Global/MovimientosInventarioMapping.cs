using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class MovimientosInventarioMapping : IEntityTypeConfiguration<MovimientosInventarios>
{
    public void Configure(EntityTypeBuilder<MovimientosInventarios> builder)
    {
        builder.ToTable("movimientos_inventario");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ProductoId)
            .HasColumnName("producto_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .HasColumnType("varchar(30)")
            .IsRequired();

        builder.Property(x => x.Cantidad)
            .HasColumnName("cantidad")
            .IsRequired();

        builder.Property(x => x.Motivo)
            .HasColumnName("motivo")
            .HasColumnType("longtext");

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.Fecha)
            .HasColumnType("datetime(6)")
            .HasColumnName("fecha")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        //Relationships
        builder.HasOne(x => x.Producto)
            .WithMany(x => x.MovimientosInventario)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Usuario)
            .WithMany(x => x.MovimientosInventario)
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
