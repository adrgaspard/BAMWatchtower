using BAMWatchtower.Modules.Towns.Domain;
using Microsoft.EntityFrameworkCore;

namespace BAMWatchtower.Modules.Towns.Data;

public class TownsDbContext(DbContextOptions<TownsDbContext> options) : DbContext(options)
{
    public DbSet<Town> Towns => Set<Town>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<TownCitizen> TownCitizens => Set<TownCitizen>();
    public DbSet<ConstructionDefinition> ConstructionDefinitions => Set<ConstructionDefinition>();
    public DbSet<TownConstruction> TownConstructions => Set<TownConstruction>();
    public DbSet<MapBuildingDefinition> MapBuildingDefinitions => Set<MapBuildingDefinition>();
    public DbSet<TownMapBuilding> TownMapBuildings => Set<TownMapBuilding>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("towns");

        modelBuilder.Entity<Town>(entity =>
        {
            entity.HasKey(t => t.MyHordesTownId);
            entity.Property(t => t.Name).HasMaxLength(200).IsRequired();
            entity.HasMany(t => t.Citizens)
                  .WithOne(c => c.Town)
                  .HasForeignKey(c => c.TownId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(t => t.Constructions)
                  .WithOne(c => c.Town)
                  .HasForeignKey(c => c.TownId)
                  .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(t => t.MapBuildings)
                  .WithOne(m => m.Town)
                  .HasForeignKey(m => m.TownId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Pseudo).HasMaxLength(100).IsRequired();
            entity.Property(p => p.AvatarUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<TownCitizen>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => new { c.TownId, c.PlayerId }).IsUnique();
            entity.HasOne(c => c.Player)
                  .WithMany()
                  .HasForeignKey(c => c.PlayerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ConstructionDefinition>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).HasMaxLength(200).IsRequired();
            entity.Property(d => d.Icon).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<TownConstruction>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => new { c.TownId, c.ConstructionDefinitionId, c.Day }).IsUnique();
            entity.HasOne(c => c.ConstructionDefinition)
                  .WithMany()
                  .HasForeignKey(c => c.ConstructionDefinitionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MapBuildingDefinition>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).HasMaxLength(200).IsRequired();
            entity.Property(d => d.Icon).HasMaxLength(100).IsRequired();
            entity.Property(d => d.Description).HasMaxLength(2000);
        });

        modelBuilder.Entity<TownMapBuilding>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.HasIndex(m => new { m.TownId, m.X, m.Y }).IsUnique();
            entity.HasOne(m => m.Definition)
                  .WithMany()
                  .HasForeignKey(m => m.DefinitionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
