namespace BAMWatchtower.Modules.Towns.Dtos;

public record DemoStatsResponse(
    List<ConstructionTempo> ConstructionTempo,
    List<WonderCooccurrence> WonderMatrix,
    List<DeathByJob> DeathByJob,
    List<SurvivalByJob> SurvivalByJob,
    List<TownSpeedRank> TownSpeed,
    List<ExplorationVelocity> ExplorationVelocity,
    List<PlayerMultiRole> PlayerMultiRole,
    List<WonderBuildWindow> WonderBuildWindows,
    List<DeathCountBySeason> DeathCountBySeason,
    List<TownSizeVsWonder> TownSizeVsWonder,
    List<PlayerDeathStreak> PlayerDeathStreaks,
    ExplorationComparison ExplorationComparison,
    List<GhostTown> GhostTowns,
    List<ConstructionRatio> ConstructionRatios,
    List<TopDeadlyDay> TopDeadlyDays,
    List<PlayerSeasonLoyalty> PlayerSeasonLoyalty,
    List<WonderFirstDayBucket> WonderFirstDayBuckets,
    List<MapBuildingDiscovery> MapBuildingDiscoveries,
    List<DeathCauseBySeason> DeathCauseBySeason,
    List<MvpPlayer> MvpPlayers
);

public record ConstructionTempo(int Day, double AvgConstructions);
public record WonderCooccurrence(string WonderA, string WonderB, int CoCount);
public record DeathByJob(string Job, string DeathType, int Count);
public record SurvivalByJob(string Job, double AvgDeathDay);
public record TownSpeedRank(string TownName, int Day, int ConstructionsBuilt, double ConstructionsPerDay);
public record ExplorationVelocity(string TownName, int Day, int ExploredCells, double CellsPerDay);
public record PlayerMultiRole(int PlayerId, string Pseudo, int UniqueJobs, int TotalTowns);
public record WonderBuildWindow(string WonderName, int FirstDay, int LastDay);
public record DeathCountBySeason(int Season, int DeathCount);
public record TownSizeVsWonder(int Size, int TownCount, double AvgWonders);
public record PlayerDeathStreak(int PlayerId, string Pseudo, string TopDeathType, int Count);
public record ExplorationComparison(int S18Avg, int S19Avg, int S18Full, int S19Full);
public record GhostTown(int MyHordesTownId, string Name, int Day, double? ExplorationPercent);
public record ConstructionRatio(string TownName, int Wonders, int Regular, double WonderRatio);
public record TopDeadlyDay(int Day, int DeathCount, string Season);
public record PlayerSeasonLoyalty(int PlayerId, string Pseudo, int S18Count, int S19Count);
public record WonderFirstDayBucket(string Range, int Count);
public record MapBuildingDiscovery(string TownName, int Day, int MapBuildingCount, int ExploredCells);
public record DeathCauseBySeason(string DeathType, int S18Count, int S19Count);
public record MvpPlayer(int PlayerId, string Pseudo, int TownCount, int WonderCount);
