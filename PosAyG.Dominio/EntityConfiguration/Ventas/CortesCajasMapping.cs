using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Ventas;

public class CortesCajasMapping : IEntityTypeConfiguration<CortesCajas>
{
    public void Configure(EntityTypeBuilder<CortesCajas> builder)
    {
        builder.ToTable("cortes_caja");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.CajaId)
            .HasColumnName("caja_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.FondoApertura)
            .HasColumnName("fondo_apertura")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.TotalVentas)
            .HasColumnName("total_ventas")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.TotalEntradas)
            .HasColumnName("total_entradas")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.TotalSalidas)
            .HasColumnName("total_salidas")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.EfectivoEsperado)
            .HasColumnName("efectivo_esperado")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.EfectivoContado)
            .HasColumnName("efectivo_contado")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.Diferencia)
            .HasColumnName("diferencia")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.Fecha)
            .HasColumnType("datetime(6)")
            .HasColumnName("fecha")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        builder.Property(x => x.Observaciones)
            .HasColumnName("observaciones")
            .HasColumnType("varchar(500)")
            .IsRequired(false);

        builder.Property(x => x.CerradoPorUsuarioId)
            .HasColumnName("cerrado_por_usuario_id")
            .IsRequired(false);

        builder.Property(x => x.MotivoCierreAjeno)
            .HasColumnName("motivo_cierre_ajeno")
            .HasColumnType("varchar(255)")
            .IsRequired(false);

        builder.HasOne(x => x.CerradoPorUsuario)
            .WithMany()
            .HasForeignKey(x => x.CerradoPorUsuarioId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        // Relationships
        builder.HasOne(x => x.Caja)
            .WithMany(x => x.CortesCaja)
            .HasForeignKey(x => x.CajaId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false); 

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
