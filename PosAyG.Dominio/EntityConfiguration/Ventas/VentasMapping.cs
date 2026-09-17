using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Ventas;

public class VentasMapping : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("ventas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Folio)
            .HasColumnName("folio")
            .HasColumnType("varchar(50)")
            .IsRequired();

        builder.HasIndex(x => x.Folio)
            .IsUnique();

        builder.Property(x => x.CajaId)
            .HasColumnName("cajaId")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.ClienteId)
            .HasColumnName("cliente_id")
            .HasColumnType("char(36)");

        builder.Property(x => x.CajaId)
            .HasColumnName("caja_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.CajeroId)
        .HasColumnName("cajero_id")
        .HasColumnType("char(36)")
        .IsRequired();

        builder.Property(x => x.SubTotal)
            .HasColumnName("subtotal")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.Descuento)
            .HasColumnName("descuento")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.Impuesto)
            .HasColumnName("impuestos")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.Total)
            .HasColumnName("total")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(x => x.MetodoPago)
            .HasColumnName("metodo_pago")
            .HasConversion<string>()
            .HasColumnType("varchar(30)")
            .IsRequired();

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.Fecha)
            .HasColumnType("datetime(6)")
            .HasColumnName("fecha")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        builder.Property(x => x.MontoEfectivo)
            .HasColumnName("monto_efectivo")
            .HasColumnType("decimal(10,2)")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.MontoTarjeta)
            .HasColumnName("monto_tarjeta")
            .HasColumnType("decimal(10,2)")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.NCF)
            .HasColumnName("ncf")
            .HasColumnType("varchar(19)")
            .IsRequired(false);

        builder.Property(x => x.Motivo)
        .HasColumnName("motivo")
        .HasColumnType("varchar(500)")
        .IsRequired(false);

        // Relationships
        builder.HasOne(x => x.Cajero)
            .WithMany(x => x.Ventas)
            .HasForeignKey(x => x.CajeroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Caja)
            .WithMany(x => x.Ventas)
            .HasForeignKey(x => x.CajaId)
            .OnDelete(DeleteBehavior.Restrict)
             .IsRequired(false);

        builder.HasOne(x => x.Cliente)
            .WithMany(x => x.Ventas)
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.DetalleVentas)
            .WithOne(x => x.Venta)
            .HasForeignKey(x => x.VentaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
