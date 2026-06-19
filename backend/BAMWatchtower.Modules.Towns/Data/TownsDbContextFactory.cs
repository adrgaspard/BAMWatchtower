using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BAMWatchtower.Modules.Towns.Data;

/// <summary>
/// Used by EF Core tools (dotnet ef migrations) at design time only.
/// </summary>
public class TownsDbContextFactory : IDesignTimeDbContextFactory<TownsDbContext>
{
    public TownsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TownsDbContext>()
            .UseNpgsql("Host=localhost;Database=bamwatchtower-dev;Username=postgres;Password=postgres")
            .Options;

        return new TownsDbContext(options);
    }
}
