using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.EntityConfiguration.Admin;

public class RolesClaimsMapping : IEntityTypeConfiguration<RolesClaims>
{
    public void Configure(EntityTypeBuilder<RolesClaims> builder)
    {
        
    }
}
