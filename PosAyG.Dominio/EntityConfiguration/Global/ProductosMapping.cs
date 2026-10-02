using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class ProductosMapping : IEntityTypeConfiguration<Productos>
{
    public void Configure(EntityTypeBuilder<Productos> builder)
    {
        builder.ToTable("productos");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.CodigoBarras)
            .HasColumnName("codigo_barras")
            .HasColumnType("varchar(100)")
            .IsRequired();

        builder.Property(x => x.CodigoBarrasImagen)
            .HasColumnName("codigo_barras_imagen")
            .HasColumnType("longblob")
            .IsRequired();

        builder.HasIndex(x => x.CodigoBarras)
            .IsUnique();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasColumnType("varchar(200)")
            .IsRequired();

        builder.Property(x => x.CategoriaId)
            .HasColumnName("categoria_id")
            .HasColumnType("char(36)");

        builder.Property(x => x.ProveedorId)
            .HasColumnName("proveedor_id")
            .HasColumnType("char(36)");

        builder.Property(x => x.PrecioCompra)
            .HasColumnName("precio_compra")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.PrecioVenta)
            .HasColumnName("precio_venta")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        //builder.Property(x => x.StockActual)
        //    .HasColumnName("stock_actual")
        //    .HasDefaultValue(0);

        //builder.Property(x => x.StockMinimo)
        //    .HasColumnName("stock_minimo")
        //    .HasDefaultValue(0);

        builder.Property(x => x.Itbis)
            .HasColumnName("itbis")
            .HasColumnType("decimal(5,2)")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.UnidadMedida)
            .HasColumnName("unidad_medida")
            .HasConversion<string>()
            .HasColumnType("varchar(20)")
            .HasDefaultValue(ProductosUnidadMedidaEnum.Unidad);

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasDefaultValue(true);

        builder.Property(x => x.Descripcion)
            .HasColumnName("descripcion")
            .HasColumnType("text")
            .IsRequired(false);

        //builder.Property(x => x.SucursalId)
        //    .HasColumnName("sucursal_id")
        //    .IsRequired();

        //builder.HasOne(x => x.Sucursal)
        //    .WithMany()
        //    .HasForeignKey(x => x.SucursalId)
        //    .OnDelete(DeleteBehavior.Restrict);

        // Relationships
        builder.HasOne(x => x.Categoria)
            .WithMany(x => x.Productos)
            .HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Proveedor)
            .WithMany(x => x.Productos)
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.DetalleVentas)
            .WithOne(x => x.Producto)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.MovimientosInventario)
            .WithOne(x => x.Producto)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.ProductoSucursales)
            .WithOne(x => x.Producto)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}