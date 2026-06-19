namespace BAMWatchtower.Modules.Towns.Domain;

public class Town
{
    public int MyHordesTownId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Season { get; set; }
    public int Day { get; set; }
    public TownStatus Status { get; set; } = TownStatus.Active;
    public int? Size { get; set; }
    public int ExploredCells { get; set; }
    public double? ExplorationPercent { get; set; }
    public DateTimeOffset LastSyncedAt { get; set; }

    public ICollection<TownCitizen> Citizens { get; set; } = [];
    public ICollection<TownConstruction> Constructions { get; set; } = [];
    public ICollection<TownMapBuilding> MapBuildings { get; set; } = [];
}

public enum TownStatus
{
    Active,
    Finished
}
