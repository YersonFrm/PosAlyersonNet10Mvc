using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class CategoriasMapping : IEntityTypeConfiguration<Categorias>
{
    public void Configure(EntityTypeBuilder<Categorias> builder)
    {
        builder.ToTable("categorias");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasColumnType("varchar(100)")
            .IsRequired();

        builder.Property(x => x.PadreId)
            .HasColumnName("padre_id")
            .HasColumnType("char(36)")
            .IsRequired(false); ;

        builder.Property(x => x.Icono)
            .HasColumnName("icono")
            .HasColumnType("varchar(100)")
            .IsRequired(false);

        // Self-referencing relationship (jerarquía padre → subcategorías)
        builder.HasOne(x => x.Padre)
            .WithMany(x => x.SubCategorias)
            .HasForeignKey(x => x.PadreId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Productos)
            .WithOne(x => x.Categoria)
            .HasForeignKey(x => x.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}