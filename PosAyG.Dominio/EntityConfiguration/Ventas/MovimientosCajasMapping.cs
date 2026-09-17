using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Ventas;

public class MovimientosCajasMapping : IEntityTypeConfiguration<MovimientosCajas>
{
    public void Configure(EntityTypeBuilder<MovimientosCajas> builder)
    {
        builder.ToTable("movimientos_caja");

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

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.Monto)
            .HasColumnName("monto")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(x => x.Concepto)
            .HasColumnName("concepto")
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.Fecha)
            .HasColumnType("datetime(6)")
            .HasColumnName("fecha")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        // Relationships
        builder.HasOne(x => x.Caja)
            .WithMany(x => x.MovimientosCaja)
            .HasForeignKey(x => x.CajaId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false); ;

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
