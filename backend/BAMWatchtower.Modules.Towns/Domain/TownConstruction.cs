namespace BAMWatchtower.Modules.Towns.Domain;

public class TownConstruction
{
    public Guid Id { get; set; }
    public int TownId { get; set; }
    public int ConstructionDefinitionId { get; set; }
    public int Day { get; set; }

    public Town Town { get; set; } = null!;
    public ConstructionDefinition ConstructionDefinition { get; set; } = null!;
}
