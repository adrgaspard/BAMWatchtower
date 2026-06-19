using Microsoft.AspNetCore.Identity;

namespace BAMWatchtower.Modules.Auth.Domain;

public class ApplicationRole : IdentityRole<Guid>
{
    public ApplicationRole() { }
    public ApplicationRole(string roleName) : base(roleName) { }
}
