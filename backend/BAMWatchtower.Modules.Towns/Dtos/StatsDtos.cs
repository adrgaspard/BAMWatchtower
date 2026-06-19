namespace BAMWatchtower.Modules.Towns.Dtos;

public record ActiveTownResponse(
    int MyHordesTownId,
    string Name,
    int Season,
    int Day,
    double? ExplorationPercent,
    int CitizenCount,
    int WonderCount
);

public record PerformanceResponse(
    List<WonderPerformance> Wonders,
    List<SeasonExploration> ExplorationBySeason,
    List<TownPerformanceSummary> TownPerformance
);

public record WonderPerformance(
    string Name,
    string Icon,
    int TownsBuilt,
    double AvgFirstDay,
    double BestDay,
    double? CompletionRate
);

public record SeasonExploration(
    int Season,
    int TownCount,
    double AvgExploration,
    int FullExplorationCount
);

public record TownPerformanceSummary(
    int MyHordesTownId,
    string Name,
    int Season,
    int Day,
    int ConstructionsBuilt,
    int WondersBuilt,
    double? ExplorationPercent,
    int MapBuildingsFound
);

public record PlayersOverviewResponse(
    int TotalPlayers,
    int ActiveAcrossSeasons,
    List<PlayerPresenceStat> TopByPresence,
    List<JobPreferenceStat> JobPreferences
);

public record PlayerPresenceStat(
    int PlayerId,
    string Pseudo,
    int TownCount,
    List<int> Seasons
);

public record JobPreferenceStat(
    string Job,
    int Count,
    double Percent
);

public record PlayerDetailResponse(
    int PlayerId,
    string Pseudo,
    string? AvatarUrl,
    int TownCount,
    List<int> SeasonNumbers,
    List<PlayerTownEntry> Towns,
    List<PlayerJobStat> JobsPlayed,
    List<PlayerDeathStat> Deaths
);

public record PlayerTownEntry(
    int TownId,
    string TownName,
    int Season,
    int Day,
    string Job,
    int? DeathDay,
    string? DeathType
);

public record PlayerJobStat(
    string Job,
    int Count
);

public record PlayerDeathStat(
    string DeathType,
    int Count
);
