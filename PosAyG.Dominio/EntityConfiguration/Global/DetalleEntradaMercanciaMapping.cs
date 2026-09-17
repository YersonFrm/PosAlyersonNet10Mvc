using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class DetalleEntradaMercanciaMapping : IEntityTypeConfiguration<DetalleEntradaMercancia>
{
    public void Configure(EntityTypeBuilder<DetalleEntradaMercancia> builder)
    {
        builder.ToTable("detalle_entrada_mercancia");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Cantidad)
            .HasColumnName("cantidad")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(x => x.CostoUnitario)
            .HasColumnName("costo_unitario")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(x => x.Subtotal)
            .HasColumnName("subtotal")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.HasOne(x => x.Producto)
            .WithMany()
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Entrada)
            .WithMany(x => x.Detalles)
            .HasForeignKey(x => x.EntradaId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired(false); // ← hacer opcional
            }
}
