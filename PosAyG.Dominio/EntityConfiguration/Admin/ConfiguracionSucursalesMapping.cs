using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Admin;
public class ConfiguracionSucursalesMapping : IEntityTypeConfiguration<Sucursales>
{
    public void Configure(EntityTypeBuilder<Sucursales> builder)
    {
        builder.ToTable("sucursales");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder.Property(x => x.RNC)
            .HasColumnName("rnc")
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.Direccion)
            .HasColumnName("direccion")
            .HasColumnType("varchar(300)")
            .IsRequired();

        builder.Property(x => x.Telefono)
            .HasColumnName("telefono")
            .HasColumnType("varchar(15)")
            .IsRequired();

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasColumnType("varchar(100)")
            .IsRequired(false);

        builder.Property(x => x.Slogan)
            .HasColumnName("slogan")
            .HasColumnType("varchar(200)")
            .IsRequired(false);

        builder.Property(x => x.Logo)
            .HasColumnName("logo")
            .HasColumnType("longblob")
            .IsRequired(false);

        builder.Property(x => x.CobrarItbis)
            .HasColumnName("cobrar_itbis")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.PorcentajeItbis)
            .HasColumnName("porcentaje_itbis")
            .HasColumnType("decimal(5,2)")
            .IsRequired()
            .HasDefaultValue(18.00);

        builder.Property(x => x.EsPrincipal)
            .HasColumnName("es_principal")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en")
            .IsRequired();

        builder.Property(x => x.ActualizadoEn)
            .HasColumnName("actualizado_en")
            .IsRequired();
    }
}
