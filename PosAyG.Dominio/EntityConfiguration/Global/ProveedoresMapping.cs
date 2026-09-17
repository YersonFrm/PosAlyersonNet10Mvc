using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class ProveedoresMapping : IEntityTypeConfiguration<Proveedores>
{
    public void Configure(EntityTypeBuilder<Proveedores> builder)
    {
        builder.ToTable("proveedores");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.RazonSocial)
            .HasColumnName("razon_social")
            .HasColumnType("varchar(200)")
            .IsRequired();

        builder.Property(x => x.Rnc)
            .HasColumnName("rnc")
            .HasColumnType("varchar(20)");

        builder.HasIndex(x => x.Rnc)
            .IsUnique();

        builder.Property(x => x.Telefono)
            .HasColumnName("telefono")
            .HasColumnType("varchar(20)");

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .IsRequired(false)
            .HasColumnType("varchar(200)");

        builder.Property(x => x.CondicionPago)
            .IsRequired(false)
            .HasColumnName("condiciones_pago")
            .HasColumnType("longtext");

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasDefaultValue(true);

        // Relationships
        builder.HasMany(x => x.Productos)
            .WithOne(x => x.Proveedor)
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}