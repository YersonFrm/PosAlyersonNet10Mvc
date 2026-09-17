using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class ProductoSucursalesMapping : IEntityTypeConfiguration<ProductoSucursales>
{
    public void Configure(EntityTypeBuilder<ProductoSucursales> builder)
    {
        builder.ToTable("producto_sucursales");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.StockActual)
            .HasColumnName("stock_actual")
            .IsRequired();

        builder.Property(x => x.StockMinimo)
            .HasColumnName("stock_minimo")
            .IsRequired();

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(x => x.Producto)
            .WithMany(x => x.ProductoSucursales)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Sucursal)
            .WithMany()
            .HasForeignKey(x => x.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        // ← Un producto solo puede estar una vez por sucursal
        builder.HasIndex(x => new { x.ProductoId, x.SucursalId })
            .IsUnique();
    }
}