namespace BAMWatchtower.Modules.Towns.Domain;

public class MapBuildingDefinition
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int MinDistance { get; set; }
    public int MaxDistance { get; set; }
    public int MaxCampers { get; set; }
    public int CampingBonus { get; set; }
    public bool IsExplorable { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset LastSyncedAt { get; set; }
}
