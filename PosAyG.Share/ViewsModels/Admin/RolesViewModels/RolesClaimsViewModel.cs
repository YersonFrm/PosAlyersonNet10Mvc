namespace PosAyG.Share.ViewsModels.Admin.RolesViewModels;

public class RolesClaimsViewModel
{
    public Guid RolId { get; set; }
    public string ClaimType { get; set; } = null!;
    public string ClaimValue { get; set; } = null!;
}
