using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Ventas;

public class DetalleCotizacionesMapping : IEntityTypeConfiguration<DetalleCotizaciones>
{
    public void Configure(EntityTypeBuilder<DetalleCotizaciones> builder)
    {
        builder.ToTable("detalle_cotizaciones");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.CotizacionId).HasColumnName("cotizacion_id").IsRequired();
        builder.Property(x => x.ProductoSucursalId).HasColumnName("producto_sucursal_id").IsRequired();
        builder.Property(x => x.ProductoId).HasColumnName("producto_id").IsRequired();
        builder.Property(x => x.NombreProducto).HasColumnName("nombre_producto").HasColumnType("varchar(200)").IsRequired();
        builder.Property(x => x.Cantidad).HasColumnName("cantidad").IsRequired();
        builder.Property(x => x.PrecioUnitario).HasColumnName("precio_unitario").HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(x => x.DescuentoLinea).HasColumnName("descuento_linea").HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(x => x.Itbis).HasColumnName("itbis").HasColumnType("decimal(5,2)").IsRequired();
        builder.Property(x => x.MontoItbis).HasColumnName("monto_itbis").HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(x => x.SubTotal).HasColumnName("subtotal").HasColumnType("decimal(10,2)").IsRequired();

        builder.HasOne(x => x.Cotizacion)
            .WithMany(x => x.Detalles)
            .HasForeignKey(x => x.CotizacionId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired(false); // ← opcional, por el Global Query Filter de Cotizaciones

        builder.HasOne(x => x.ProductoSucursal)
            .WithMany()
            .HasForeignKey(x => x.ProductoSucursalId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
