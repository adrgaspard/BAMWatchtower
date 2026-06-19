using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Auth.Data;
using BAMWatchtower.Modules.Auth.Domain;
using BAMWatchtower.Modules.Auth.Extensions;
using BAMWatchtower.Modules.Towns.Data;
using BAMWatchtower.Modules.Towns.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

var connectionString = builder.Configuration.GetConnectionString("bamwatchtower-db")
    ?? throw new InvalidOperationException("Connection string 'bamwatchtower-db' not found.");

// Only DbContexts needed — no Identity/DataProtection stack required in the Migrator
builder.Services.AddAuthDbContext(connectionString);
builder.Services.AddTownsDbContext(connectionString);

builder.Services.AddHostedService<MigrationService>();

var host = builder.Build();
host.Run();

class MigrationService(
    IServiceProvider services,
    ILogger<MigrationService> logger,
    IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = services.CreateScope();

        logger.LogInformation("Applying Auth migrations...");
        await MigrateSafeAsync(scope.ServiceProvider.GetRequiredService<AuthDbContext>(), stoppingToken);

        logger.LogInformation("Applying Towns migrations...");
        await MigrateSafeAsync(scope.ServiceProvider.GetRequiredService<TownsDbContext>(), stoppingToken);

        logger.LogInformation("Seeding reference data...");
        await SeedRolesAsync(scope.ServiceProvider.GetRequiredService<AuthDbContext>(), stoppingToken);

        logger.LogInformation("Migrations complete.");
        lifetime.StopApplication();
    }

    /// Ensures the database exists before migrating, avoiding the expected
    /// "table __EFMigrationsHistory not found" error on first run.
    private static async Task MigrateSafeAsync(DbContext db, CancellationToken ct)
    {
        var creator = db.GetService<IRelationalDatabaseCreator>();
        if (!await creator.ExistsAsync(ct))
            await creator.CreateAsync(ct);

        await db.Database.MigrateAsync(ct);
    }

    /// Seeds VIEWER / EDITOR / ADMIN roles via EF Core directly (no RoleManager / DataProtection needed).
    /// Removes any obsolete roles left over from previous versions.
    private static async Task SeedRolesAsync(AuthDbContext db, CancellationToken ct)
    {
        string[] validRoles = [Roles.Viewer, Roles.Editor, Roles.Admin];

        // Remove obsolete roles
        var obsolete = db.Roles.Where(r => !validRoles.Contains(r.Name!));
        db.Roles.RemoveRange(obsolete);

        // Add missing roles
        var existing = await db.Roles.Select(r => r.Name!).ToListAsync(ct);
        foreach (var name in validRoles.Except(existing))
            db.Roles.Add(new ApplicationRole(name) { NormalizedName = name.ToUpperInvariant() });

        await db.SaveChangesAsync(ct);
    }
}
