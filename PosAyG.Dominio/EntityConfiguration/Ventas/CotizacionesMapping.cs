using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Ventas;

public class CotizacionesMapping : IEntityTypeConfiguration<Cotizaciones>
{
    public void Configure(EntityTypeBuilder<Cotizaciones> builder)
    {
        builder.ToTable("cotizaciones");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.Folio).HasColumnName("folio").HasColumnType("varchar(30)").IsRequired();
        builder.Property(x => x.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(x => x.VendedorId).HasColumnName("vendedor_id").IsRequired();
        builder.Property(x => x.SucursalId).HasColumnName("sucursal_id").IsRequired();
        builder.Property(x => x.SubTotal).HasColumnName("subtotal").HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(x => x.Descuento).HasColumnName("descuento").HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(x => x.Impuesto).HasColumnName("impuesto").HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(x => x.Total).HasColumnName("total").HasColumnType("decimal(10,2)").IsRequired();
        builder.Property(x => x.CondicionesPago).HasColumnName("condiciones_pago").HasColumnType("varchar(300)").IsRequired(false);
        builder.Property(x => x.Notas).HasColumnName("notas").HasColumnType("varchar(500)").IsRequired(false);
        builder.Property(x => x.FechaEmision).HasColumnName("fecha_emision").IsRequired();
        builder.Property(x => x.FechaVencimiento).HasColumnName("fecha_vencimiento").IsRequired();
        builder.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>().IsRequired();
        builder.Property(x => x.VentaId).HasColumnName("venta_id").IsRequired(false);

        builder.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Vendedor).WithMany().HasForeignKey(x => x.VendedorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Sucursal).WithMany().HasForeignKey(x => x.SucursalId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Venta).WithMany().HasForeignKey(x => x.VentaId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);
    }
}


