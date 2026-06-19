namespace BAMWatchtower.Modules.Towns.Domain;

public class ConstructionDefinition
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int MaxLevel { get; set; }
    public bool IsWonder { get; set; }
    public DateTimeOffset LastSyncedAt { get; set; }
}
