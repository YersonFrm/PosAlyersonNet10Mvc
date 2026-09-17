using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class DetalleVentasMapping : IEntityTypeConfiguration<DetallesVentas>
{
    public void Configure(EntityTypeBuilder<DetallesVentas> builder)
    {
        builder.ToTable("detalle_ventas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.VentaId)
            .HasColumnName("venta_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.ProductoId)
            .HasColumnName("producto_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.Cantidad)
            .HasColumnName("cantidad")
            .IsRequired();

        builder.Property(x => x.PrecioUnitario)
            .HasColumnName("precio_unitario")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(x => x.DescuentoLinea)
            .HasColumnName("descuento_linea")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.SubTotal)
            .HasColumnName("subtotal")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Relationships
        builder.HasOne(x => x.Venta)
            .WithMany(x => x.DetalleVentas)
            .HasForeignKey(x => x.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Producto)
            .WithMany(x => x.DetalleVentas)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.Itbis)
            .HasColumnName("itbis")
            .HasColumnType("decimal(5,2)")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.MontoItbis)
            .HasColumnName("monto_itbis")
            .HasColumnType("decimal(10,2)")
            .IsRequired()
            .HasDefaultValue(0);
    }
}
