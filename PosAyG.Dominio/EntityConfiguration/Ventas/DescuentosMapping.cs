using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Ventas;

public class DescuentosMapping : IEntityTypeConfiguration<Descuentos>
{
    public void Configure(EntityTypeBuilder<Descuentos> builder)
    {
        builder.ToTable("descuentos");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Valor)
            .HasColumnName("valor")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(x => x.PrecioConDescuento)
            .HasColumnName("precio_con_descuento")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.FechaExpiracion)
            .HasColumnName("fecha_expiracion")
            .IsRequired();

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .IsRequired();

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en")
            .IsRequired();

        //builder.HasOne(x => x.Producto)
        //    .WithMany()
        //    .HasForeignKey(x => x.ProductoId)
        //    .OnDelete(DeleteBehavior.Restrict);

        //// Un producto solo puede tener un descuento activo
        //builder.HasIndex(x => new { x.ProductoId, x.Estado })
        //    .IsUnique()
        //    .HasFilter("[estado] = 1");

        // WithMany(p => p.Descuentos): sin la inversa, EF trataba ProductoSucursales.Descuentos como
        // otra relación y le creaba una FK sombra (ProductoSucursalesId) siempre nula, por lo que
        // esa colección salía vacía en cualquier Include o subconsulta.
        builder.HasOne(x => x.ProductoSucursal)
            .WithMany(p => p.Descuentos)
            .HasForeignKey(x => x.ProductoSucursalId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false); 

        // Un producto solo puede tener un descuento activo
        builder.HasIndex(x => new { x.ProductoSucursalId, x.Estado })
            .IsUnique()
            .HasFilter("[estado] = 1");
    }
}
