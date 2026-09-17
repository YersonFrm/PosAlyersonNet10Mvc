using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Global;

public class ClientesMapping : IEntityTypeConfiguration<Clientes>
{
    public void Configure(EntityTypeBuilder<Clientes> builder)
    {
        builder.ToTable("clientes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("char(36)")
            .IsRequired()
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasColumnType("varchar(200)")
            .IsRequired();

        builder.Property(x => x.Telefono)
            .HasColumnName("telefono")
            .HasColumnType("varchar(20)");

        builder.Property(x => x.Email)
            .IsRequired(false)
            .HasColumnName("email")
            .HasColumnType("varchar(200)");

        builder.Property(x => x.RncCedula)
            .HasColumnName("rnc_cedula")
            .HasColumnType("varchar(20)");

        // En MySQL el índice único sobre nullable se maneja diferente,
        // NULL no viola la unicidad por defecto en MySQL
        builder.HasIndex(x => x.RncCedula)
            .IsUnique();

        builder.Property(x => x.LimiteCredito)
            .HasColumnName("limite_credito")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.SaldoDeuda)
            .HasColumnName("saldo_deuda")
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.Puntos)
            .HasColumnName("puntos")
            .HasDefaultValue(0);

        builder.Property(x => x.CreadoEn)
            .HasColumnType("datetime(6)")
            .HasColumnName("creado_en")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasDefaultValue(true);


        // Relationships
        builder.HasMany(x => x.Ventas)
            .WithOne(x => x.Cliente)
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}