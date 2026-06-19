using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BAMWatchtower.Modules.Auth.Data;

/// <summary>
/// Used by EF Core tools (dotnet ef migrations) at design time only.
/// </summary>
public class AuthDbContextFactory : IDesignTimeDbContextFactory<AuthDbContext>
{
    public AuthDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseNpgsql("Host=localhost;Database=bamwatchtower-dev;Username=postgres;Password=postgres")
            .Options;

        return new AuthDbContext(options);
    }
}
