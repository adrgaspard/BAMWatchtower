namespace BAMWatchtower.Modules.Towns.Domain;

public class TownCitizen
{
    public Guid Id { get; set; }
    public int TownId { get; set; }
    public int PlayerId { get; set; }
    public JobType Job { get; set; }
    public int? DeathDay { get; set; }
    public DeathType? DeathType { get; set; }
    public bool IsBanished { get; set; }
    public DateTimeOffset LastSyncedAt { get; set; }

    public Town Town { get; set; } = null!;
    public Player Player { get; set; } = null!;
}
