namespace BAMWatchtower.Modules.Towns.Services;

public class DashboardStats
{
    public int TotalTowns { get; set; }
    public int TotalPlayers { get; set; }
    public int TotalCitizens { get; set; }
    public double? AverageExploration { get; set; }
    public List<WonderStat> Wonders { get; set; } = [];
    public List<PlayerStat> TopPlayers { get; set; } = [];
    public List<KeyValuePair> DeathDistribution { get; set; } = [];
    public List<KeyValuePair> JobDistribution { get; set; } = [];
    public List<TownSummary> TownSummaries { get; set; } = [];
}

public class WonderStat
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int TownsBuilt { get; set; }
    public double AvgFirstDay { get; set; }
}

public class PlayerStat
{
    public int Id { get; set; }
    public string Pseudo { get; set; } = string.Empty;
    public int TownCount { get; set; }
}

public class KeyValuePair
{
    public string Key { get; set; } = string.Empty;
    public int Value { get; set; }
}

public class TownSummary
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Season { get; set; }
    public int Day { get; set; }
    public double? ExplorationPercent { get; set; }
    public int CitizenCount { get; set; }
    public int ConstructionCount { get; set; }
    public int MapBuildingCount { get; set; }
    public int WonderCount { get; set; }
}
