using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class ProductoImagenesMapping : IEntityTypeConfiguration<ProductoImagenes>
{
    public void Configure(EntityTypeBuilder<ProductoImagenes> builder)
    {
        builder.ToTable("producto_imagenes");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.ProductoId).HasColumnName("producto_id").IsRequired();
        builder.Property(x => x.RutaRelativa).HasColumnName("ruta_relativa").HasColumnType("varchar(300)").IsRequired();
        builder.Property(x => x.Orden).HasColumnName("orden").IsRequired();
        builder.Property(x => x.CreadoEn).HasColumnName("creado_en").IsRequired();

        builder.Property(x => x.EsPrincipal).HasColumnName("es_principal").IsRequired();

        builder.HasOne(x => x.Producto)
            .WithMany(x => x.Imagenes)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict); 
    }
}