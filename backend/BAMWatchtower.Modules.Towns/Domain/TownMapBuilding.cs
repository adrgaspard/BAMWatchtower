namespace BAMWatchtower.Modules.Towns.Domain;

public class TownMapBuilding
{
    public Guid Id { get; set; }
    public int TownId { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int DefinitionId { get; set; }
    public int RemainingDigs { get; set; }

    public Town Town { get; set; } = null!;
    public MapBuildingDefinition Definition { get; set; } = null!;
}
