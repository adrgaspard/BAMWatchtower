using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Towns.Data;
using BAMWatchtower.Modules.Towns.Domain;
using BAMWatchtower.Modules.Towns.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BAMWatchtower.Modules.Towns.Services;

public class TownService
{
    private readonly TownsDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<TownService> _logger;

    private static readonly HashSet<int> WonderIds = [123, 126, 129, 130, 132, 159];

    public TownService(TownsDbContext db, ICurrentUser currentUser, ILogger<TownService> logger)
    {
        _db = db;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<List<TownListItem>>> GetAllAsync(CancellationToken ct = default)
    {
        var towns = await _db.Towns
            .OrderByDescending(t => t.Season)
            .Select(t => new TownListItem(
                t.MyHordesTownId, t.Name, t.Season, t.Day, t.Status, t.Size,
                t.ExplorationPercent,
                t.Citizens.Count,
                t.Constructions.Count,
                t.MapBuildings.Count,
                t.LastSyncedAt
            ))
            .ToListAsync(ct);

        return Result.Success(towns);
    }

    public async Task<Result<TownResponse>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var town = await _db.Towns
            .Include(t => t.Citizens).ThenInclude(c => c.Player)
            .Include(t => t.Constructions).ThenInclude(c => c.ConstructionDefinition)
            .Include(t => t.MapBuildings).ThenInclude(m => m.Definition)
            .FirstOrDefaultAsync(t => t.MyHordesTownId == id, ct);

        if (town is null)
            return Result.Failure<TownResponse>(Error.NotFound(nameof(Town), id));

        var response = new TownResponse(
            town.MyHordesTownId,
            town.Name,
            town.Season,
            town.Day,
            town.Status,
            town.Size,
            town.ExploredCells,
            town.ExplorationPercent,
            town.LastSyncedAt,
            town.Citizens.Select(c => new TownCitizenResponse(
                c.Id, c.TownId, c.PlayerId, c.Player.Pseudo, c.Job,
                c.DeathDay, c.DeathType, c.IsBanished
            )).ToList(),
            town.Constructions.Select(c => new TownConstructionResponse(
                c.Id, c.TownId, c.ConstructionDefinitionId,
                c.ConstructionDefinition.Name, c.ConstructionDefinition.Icon,
                c.ConstructionDefinition.IsWonder, c.Day
            )).ToList(),
            town.MapBuildings.Select(m => new TownMapBuildingResponse(
                m.Id, m.TownId, m.X, m.Y, m.DefinitionId,
                m.Definition.Name, m.Definition.Description, m.Definition.Icon,
                m.Definition.MinDistance, m.Definition.MaxDistance,
                m.RemainingDigs
            )).ToList()
        );

        return Result.Success(response);
    }

    public async Task<Result> UpdateStatusAsync(int id, UpdateTownStatusRequest request, CancellationToken ct = default)
    {
        if (!_currentUser.IsAuthenticated)
            return Result.Failure(Error.Forbidden());

        var town = await _db.Towns.FindAsync([id], ct);
        if (town is null)
            return Result.Failure(Error.NotFound(nameof(Town), id));

        town.Status = request.Status;
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Town {Id} status updated to {Status}", id, request.Status);
        return Result.Success();
    }

    public async Task<Result<DashboardStats>> GetStatsAsync(CancellationToken ct = default)
    {
        var towns = await _db.Towns
            .Select(t => new { t.MyHordesTownId, t.Name, t.Season, t.Day, t.ExploredCells, t.ExplorationPercent, t.Size })
            .ToListAsync(ct);

        var totalTowns = towns.Count;
        var totalPlayers = await _db.Players.CountAsync(ct);
        var totalCitizens = await _db.TownCitizens.CountAsync(ct);
        var avgExploration = towns.Count > 0 ? towns.Average(t => t.ExplorationPercent) : (double?)null;

        var allWonderConstructions = await _db.TownConstructions
            .Where(c => WonderIds.Contains(c.ConstructionDefinitionId))
            .Select(c => new { c.TownId, c.ConstructionDefinitionId, c.Day })
            .ToListAsync(ct);

        var wonderDefs = await _db.ConstructionDefinitions
            .Where(cd => WonderIds.Contains(cd.Id))
            .ToListAsync(ct);

        var wonders = wonderDefs.Select(cd =>
        {
            var constructions = allWonderConstructions.Where(c => c.ConstructionDefinitionId == cd.Id).ToList();
            var townIds = constructions.Select(c => c.TownId).Distinct().ToList();
            return new WonderStat
            {
                Id = cd.Id, Name = cd.Name, Icon = cd.Icon,
                TownsBuilt = townIds.Count,
                AvgFirstDay = townIds.Count > 0
                    ? townIds.Select(tid => constructions.Where(c => c.TownId == tid).Min(c => c.Day)).Average()
                    : 0
            };
        }).ToList();

        var topPlayers = await _db.TownCitizens
            .GroupBy(c => new { c.PlayerId, c.Player.Pseudo })
            .Select(g => new { g.Key.PlayerId, g.Key.Pseudo, TownCount = g.Select(c => c.TownId).Distinct().Count() })
            .OrderByDescending(x => x.TownCount)
            .Take(20)
            .ToListAsync(ct);

        var deathDistribution = await _db.TownCitizens
            .Where(c => c.DeathType != null)
            .GroupBy(c => c.DeathType!.Value)
            .Select(g => new KeyValuePair { Key = g.Key.ToString(), Value = g.Count() })
            .OrderByDescending(x => x.Value)
            .Take(10)
            .ToListAsync(ct);

        var jobDistribution = await _db.TownCitizens
            .GroupBy(c => c.Job)
            .Select(g => new KeyValuePair { Key = g.Key.ToString(), Value = g.Count() })
            .OrderByDescending(x => x.Value)
            .ToListAsync(ct);

        var citizenCounts = await _db.TownCitizens
            .GroupBy(c => c.TownId).Select(g => new { TownId = g.Key, Count = g.Count() }).ToListAsync(ct);

        var constructionCounts = await _db.TownConstructions
            .GroupBy(c => c.TownId).Select(g => new { TownId = g.Key, Count = g.Count() }).ToListAsync(ct);

        var mapBuildingCounts = await _db.TownMapBuildings
            .GroupBy(m => m.TownId).Select(g => new { TownId = g.Key, Count = g.Count() }).ToListAsync(ct);

        var wonderCounts = await _db.TownConstructions
            .Where(c => WonderIds.Contains(c.ConstructionDefinitionId))
            .Select(c => new { c.TownId, c.ConstructionDefinitionId }).Distinct()
            .GroupBy(c => c.TownId).Select(g => new { TownId = g.Key, Count = g.Count() }).ToListAsync(ct);

        var townSummaries = towns.Select(t => new TownSummary
        {
            Id = t.MyHordesTownId, Name = t.Name, Season = t.Season, Day = t.Day,
            ExplorationPercent = t.ExplorationPercent,
            CitizenCount = citizenCounts.FirstOrDefault(c => c.TownId == t.MyHordesTownId)?.Count ?? 0,
            ConstructionCount = constructionCounts.FirstOrDefault(c => c.TownId == t.MyHordesTownId)?.Count ?? 0,
            MapBuildingCount = mapBuildingCounts.FirstOrDefault(c => c.TownId == t.MyHordesTownId)?.Count ?? 0,
            WonderCount = wonderCounts.FirstOrDefault(c => c.TownId == t.MyHordesTownId)?.Count ?? 0
        }).ToList();

        return Result.Success(new DashboardStats
        {
            TotalTowns = totalTowns, TotalPlayers = totalPlayers, TotalCitizens = totalCitizens,
            AverageExploration = avgExploration, Wonders = wonders,
            TopPlayers = topPlayers.Select(p => new PlayerStat { Id = p.PlayerId, Pseudo = p.Pseudo, TownCount = p.TownCount }).ToList(),
            DeathDistribution = deathDistribution, JobDistribution = jobDistribution, TownSummaries = townSummaries
        });
    }

    public async Task<Result<ActiveTownResponse?>> GetActiveTownAsync(CancellationToken ct = default)
    {
        var town = await _db.Towns
            .Where(t => t.Status != TownStatus.Finished)
            .OrderByDescending(t => t.Season)
            .ThenByDescending(t => t.Day)
            .Select(t => new ActiveTownResponse(
                t.MyHordesTownId, t.Name, t.Season, t.Day,
                t.ExplorationPercent,
                t.Citizens.Count,
                t.Constructions.Count(c => WonderIds.Contains(c.ConstructionDefinitionId))
            ))
            .FirstOrDefaultAsync(ct);

        return Result.Success(town);
    }

    public async Task<Result<PerformanceResponse>> GetPerformanceAsync(CancellationToken ct = default)
    {
        var allWonderConstructions = await _db.TownConstructions
            .Where(c => WonderIds.Contains(c.ConstructionDefinitionId))
            .Select(c => new { c.TownId, c.ConstructionDefinitionId, c.Day, c.ConstructionDefinition.Name, c.ConstructionDefinition.Icon })
            .ToListAsync(ct);

        var wonderDefs = await _db.ConstructionDefinitions
            .Where(cd => WonderIds.Contains(cd.Id))
            .ToListAsync(ct);

        var totalTowns = await _db.Towns.CountAsync(ct);

        var wonderPerformance = wonderDefs.Select(cd =>
        {
            var constructions = allWonderConstructions.Where(c => c.ConstructionDefinitionId == cd.Id).ToList();
            var townIds = constructions.Select(c => c.TownId).Distinct().ToList();
            return new WonderPerformance(
                cd.Name, cd.Icon, townIds.Count,
                townIds.Count > 0 ? townIds.Select(tid => constructions.Where(c => c.TownId == tid).Min(c => c.Day)).Average() : 0,
                townIds.Count > 0 ? townIds.Select(tid => constructions.Where(c => c.TownId == tid).Min(c => c.Day)).Min() : 0,
                totalTowns > 0 ? (double)townIds.Count / totalTowns * 100 : 0
            );
        }).ToList();

        var seasonExploration = (await _db.Towns
            .GroupBy(t => t.Season)
            .Select(g => new { g.Key, Count = g.Count(), Avg = g.Average(t => t.ExplorationPercent) ?? 0, FullCount = g.Count(t => t.ExplorationPercent >= 100) })
            .OrderBy(s => s.Key)
            .ToListAsync(ct))
            .Select(g => new SeasonExploration(g.Key, g.Count, g.Avg, g.FullCount))
            .ToList();

        var townPerformance = await _db.Towns
            .OrderByDescending(t => t.Season)
            .Select(t => new TownPerformanceSummary(
                t.MyHordesTownId, t.Name, t.Season, t.Day,
                t.Constructions.Count,
                t.Constructions.Count(c => WonderIds.Contains(c.ConstructionDefinitionId)),
                t.ExplorationPercent,
                t.MapBuildings.Count
            ))
            .ToListAsync(ct);

        return Result.Success(new PerformanceResponse(wonderPerformance, seasonExploration, townPerformance));
    }

    public async Task<Result<PlayersOverviewResponse>> GetPlayersOverviewAsync(CancellationToken ct = default)
    {
        var totalPlayers = await _db.Players.CountAsync(ct);
        var totalTowns = await _db.Towns.CountAsync(ct);
        var seasonCounts = await _db.Towns.GroupBy(t => t.Season).Select(g => g.Key).Distinct().CountAsync(ct);

        var topByPresenceRaw = await _db.TownCitizens
            .GroupBy(c => new { c.PlayerId, c.Player.Pseudo })
            .Select(g => new { g.Key.PlayerId, g.Key.Pseudo, TownCount = g.Select(c => c.TownId).Distinct().Count(), Seasons = g.Select(c => c.Town.Season).Distinct().OrderBy(s => s).ToList() })
            .OrderByDescending(x => x.TownCount)
            .Take(30)
            .ToListAsync(ct);

        var topByPresence = topByPresenceRaw.Select(x => new PlayerPresenceStat(x.PlayerId, x.Pseudo, x.TownCount, x.Seasons)).ToList();

        var totalJobCount = await _db.TownCitizens.CountAsync(ct);
        var jobsRaw = await _db.TownCitizens
            .GroupBy(c => c.Job)
            .Select(g => new { Job = g.Key.ToString(), Count = g.Count() })
            .OrderByDescending(j => j.Count)
            .ToListAsync(ct);

        var jobs = jobsRaw.Select(j => new JobPreferenceStat(
            j.Job, j.Count,
            totalJobCount > 0 ? (double)j.Count / totalJobCount * 100 : 0
        )).ToList();

        return Result.Success(new PlayersOverviewResponse(totalPlayers, seasonCounts, topByPresence, jobs));
    }

    public async Task<Result<PlayerDetailResponse>> GetPlayerDetailAsync(int playerId, CancellationToken ct = default)
    {
        var player = await _db.Players.FindAsync([playerId], ct);
        if (player is null)
            return Result.Failure<PlayerDetailResponse>(Error.NotFound(nameof(Player), playerId));

        var towns = await _db.TownCitizens
            .Where(c => c.PlayerId == playerId)
            .OrderByDescending(c => c.Town.Season)
            .ThenBy(c => c.Town.Day)
            .Select(c => new PlayerTownEntry(
                c.TownId, c.Town.Name, c.Town.Season, c.Town.Day,
                c.Job.ToString(), c.DeathDay,
                c.DeathType.HasValue ? c.DeathType.Value.ToString() : null
            ))
            .ToListAsync(ct);

        var jobCounts = towns.GroupBy(t => t.Job)
            .Select(g => new PlayerJobStat(g.Key, g.Count()))
            .OrderByDescending(j => j.Count)
            .ToList();

        var deathCounts = towns.Where(t => t.DeathType != null)
            .GroupBy(t => t.DeathType!)
            .Select(g => new PlayerDeathStat(g.Key, g.Count()))
            .OrderByDescending(d => d.Count)
            .ToList();

        var seasonNumbers = towns.Select(t => t.Season).Distinct().OrderBy(s => s).ToList();

        return Result.Success(new PlayerDetailResponse(
            player.Id, player.Pseudo, player.AvatarUrl,
            towns.Count, seasonNumbers, towns, jobCounts, deathCounts
        ));
    }

    public async Task<Result<DemoStatsResponse>> GetDemoStatsAsync(CancellationToken ct = default)
    {
        var towns = await _db.Towns.Include(t => t.Constructions).ThenInclude(c => c.ConstructionDefinition).ToListAsync(ct);
        var citizens = await _db.TownCitizens.Include(c => c.Player).ToListAsync(ct);
        var allConstructions = towns.SelectMany(t => t.Constructions).ToList();

        // 1. Construction tempo by day
        var constructionTempo = allConstructions
            .GroupBy(c => c.Day)
            .Select(g => new ConstructionTempo(g.Key, Math.Round((double)g.Count() / towns.Count, 2)))
            .OrderBy(x => x.Day).ToList();

        // 2. Wonder co-occurrence matrix (top pairs)
        var wonderIds = new HashSet<int> { 123, 126, 129, 130, 132, 159 };
        var townWonders = towns.Select(t => new {
            t.MyHordesTownId,
            Wonders = t.Constructions.Where(c => wonderIds.Contains(c.ConstructionDefinitionId)).Select(c => c.ConstructionDefinitionId).Distinct().ToList()
        }).Where(t => t.Wonders.Count >= 2).ToList();

        var wonderPairs = new List<WonderCooccurrence>();
        foreach (var tw in townWonders)
            for (int i = 0; i < tw.Wonders.Count; i++)
                for (int j = i + 1; j < tw.Wonders.Count; j++)
                {
                    var wa = allConstructions.First(c => c.ConstructionDefinitionId == tw.Wonders[i]).ConstructionDefinition.Name;
                    var wb = allConstructions.First(c => c.ConstructionDefinitionId == tw.Wonders[j]).ConstructionDefinition.Name;
                    wonderPairs.Add(new WonderCooccurrence(wa, wb, 1));
                }
        var wonderMatrix = wonderPairs.GroupBy(p => (p.WonderA, p.WonderB)).Select(g => new WonderCooccurrence(g.Key.WonderA, g.Key.WonderB, g.Count())).OrderByDescending(p => p.CoCount).Take(10).ToList();

        // 3. Death type by job (top combos)
        var deathByJob = citizens.Where(c => c.DeathType != null)
            .GroupBy(c => new { Job = c.Job.ToString(), Death = c.DeathType!.Value.ToString() })
            .Select(g => new DeathByJob(g.Key.Job, g.Key.Death, g.Count()))
            .OrderByDescending(x => x.Count).Take(15).ToList();

        // 4. Survival by job
        var survivalByJob = citizens.Where(c => c.DeathDay != null)
            .GroupBy(c => c.Job)
            .Select(g => new SurvivalByJob(g.Key.ToString(), Math.Round(g.Average(c => (double)c.DeathDay!), 1)))
            .OrderBy(x => x.AvgDeathDay).ToList();

        // 5. Town speed ranking
        var townSpeed = towns.Select(t => new TownSpeedRank(t.Name, t.Day, t.Constructions.Count, Math.Round(t.Day > 0 ? (double)t.Constructions.Count / t.Day : 0, 2)))
            .OrderByDescending(x => x.ConstructionsPerDay).Take(15).ToList();

        // 6. Exploration velocity
        var explorationVelocity = towns.Where(t => t.ExploredCells > 0)
            .Select(t => new ExplorationVelocity(t.Name, t.Day, t.ExploredCells, Math.Round(t.Day > 0 ? (double)t.ExploredCells / t.Day : 0, 1)))
            .OrderByDescending(x => x.CellsPerDay).Take(15).ToList();

        // 7. Player multi-role
        var playerMultiRole = citizens.GroupBy(c => new { c.PlayerId, c.Player.Pseudo })
            .Select(g => new PlayerMultiRole(g.Key.PlayerId, g.Key.Pseudo, g.Select(c => c.Job).Distinct().Count(), g.Select(c => c.TownId).Distinct().Count()))
            .OrderByDescending(p => p.UniqueJobs).ThenByDescending(p => p.TotalTowns).Take(15).ToList();

        // 8. Wonder build windows
        var wonderBuildWindows = wonderIds.Select(wid => {
            var builds = allConstructions.Where(c => c.ConstructionDefinitionId == wid).ToList();
            var name = builds.FirstOrDefault()?.ConstructionDefinition.Name ?? "";
            return new WonderBuildWindow(name, builds.Count > 0 ? builds.Min(c => c.Day) : 0, builds.Count > 0 ? builds.Max(c => c.Day) : 0);
        }).OrderBy(w => w.FirstDay).ToList();

        // 9. Death count by season
        var deathCountBySeason = citizens.Where(c => c.DeathDay != null)
            .GroupBy(c => c.Town.Season)
            .Select(g => new DeathCountBySeason(g.Key, g.Count()))
            .OrderBy(x => x.Season).ToList();

        // 10. Town size vs wonder count
        var townSizeVsWonder = towns.Where(t => t.Size != null).GroupBy(t => t.Size!.Value)
            .Select(g => new TownSizeVsWonder(g.Key, g.Count(), Math.Round(g.Average(t => (double)t.Constructions.Count(c => wonderIds.Contains(c.ConstructionDefinitionId))), 1)))
            .OrderBy(x => x.Size).ToList();

        // 11. Player death streaks
        var playerDeathStreaks = citizens.Where(c => c.DeathType != null)
            .GroupBy(c => new { c.PlayerId, c.Player.Pseudo, c.DeathType })
            .Select(g => new { g.Key.PlayerId, g.Key.Pseudo, DeathType = g.Key.DeathType!.Value.ToString(), Count = g.Count() })
            .GroupBy(x => new { x.PlayerId, x.Pseudo })
            .Select(g => g.OrderByDescending(x => x.Count).First())
            .Select(x => new PlayerDeathStreak(x.PlayerId, x.Pseudo, x.DeathType, x.Count))
            .OrderByDescending(x => x.Count).Take(12).ToList();

        // 12. Exploration comparison
        var s18Towns = towns.Where(t => t.Season == 18).ToList();
        var s19Towns = towns.Where(t => t.Season == 19).ToList();
        var explorationComparison = new ExplorationComparison(
            s18Towns.Count > 0 ? (int)s18Towns.Average(t => t.ExplorationPercent ?? 0) : 0,
            s19Towns.Count > 0 ? (int)s19Towns.Average(t => t.ExplorationPercent ?? 0) : 0,
            s18Towns.Count(t => (t.ExplorationPercent ?? 0) >= 100),
            s19Towns.Count(t => (t.ExplorationPercent ?? 0) >= 100)
        );

        // 13. Ghost towns
        var ghostTowns = towns.Where(t => (t.ExplorationPercent ?? 0) < 30)
            .Select(t => new GhostTown(t.MyHordesTownId, t.Name, t.Day, t.ExplorationPercent))
            .OrderBy(t => t.ExplorationPercent).ToList();

        // 14. Construction ratio
        var constructionRatios = towns.Select(t => {
            var wonders = t.Constructions.Count(c => wonderIds.Contains(c.ConstructionDefinitionId));
            var regular = t.Constructions.Count - wonders;
            return new ConstructionRatio(t.Name, wonders, regular, regular > 0 ? Math.Round((double)wonders / regular * 100, 1) : 0);
        }).OrderByDescending(r => r.WonderRatio).Take(15).ToList();

        // 15. Top deadly day
        var topDeadlyDays = citizens.Where(c => c.DeathDay != null)
            .GroupBy(c => new { c.DeathDay!.Value, Season = c.Town.Season < 19 ? "S18" : "S19" })
            .Select(g => new TopDeadlyDay(g.Key.Value, g.Count(), g.Key.Season))
            .OrderByDescending(x => x.DeathCount).Take(8).ToList();

        // 16. Player season loyalty
        var playerSeasonLoyalty = citizens.GroupBy(c => new { c.PlayerId, c.Player.Pseudo })
            .Select(g => new PlayerSeasonLoyalty(g.Key.PlayerId, g.Key.Pseudo, g.Count(c => c.Town.Season == 18), g.Count(c => c.Town.Season == 19)))
            .Where(p => p.S18Count > 0 && p.S19Count > 0)
            .OrderByDescending(p => p.S18Count + p.S19Count).Take(15).ToList();

        // 17. Wonder first day buckets
        var buckets = new[] { (0, 3), (3, 5), (5, 7), (7, 10), (10, 20) };
        var wonderFirstDayBuckets = buckets.Select(b => {
            var count = allConstructions.Where(c => wonderIds.Contains(c.ConstructionDefinitionId)).GroupBy(c => c.TownId).Select(g => g.Min(c => c.Day)).Count(d => d >= b.Item1 && d < b.Item2);
            return new WonderFirstDayBucket($"J{b.Item1}-{b.Item2}", count);
        }).ToList();

        // 18. Map building discovery rate
        var mapBuildingDiscoveries = towns.Where(t => t.MapBuildings.Count > 0)
            .Select(t => new MapBuildingDiscovery(t.Name, t.Day, t.MapBuildings.Count, t.ExploredCells))
            .OrderByDescending(m => m.MapBuildingCount).Take(15).ToList();

        // 19. Death cause by season
        var deathCauseBySeason = citizens.Where(c => c.DeathType != null)
            .GroupBy(c => new { DeathType = c.DeathType!.Value.ToString(), Season = c.Town.Season < 19 ? 18 : 19 })
            .GroupBy(g => g.Key.DeathType)
            .Select(g => new DeathCauseBySeason(g.Key, g.Where(x => x.Key.Season == 18).Sum(x => x.Count()), g.Where(x => x.Key.Season == 19).Sum(x => x.Count())))
            .OrderByDescending(x => x.S18Count + x.S19Count).Take(8).ToList();

        // 20. MVP players
        var mvpPlayers = citizens.GroupBy(c => new { c.PlayerId, c.Player.Pseudo })
            .Select(g => new MvpPlayer(g.Key.PlayerId, g.Key.Pseudo, g.Select(c => c.TownId).Distinct().Count(), g.Sum(c => c.Town.Constructions.Count(wc => wonderIds.Contains(wc.ConstructionDefinitionId)))))
            .OrderByDescending(p => p.WonderCount).Take(12).ToList();

        return Result.Success(new DemoStatsResponse(
            constructionTempo, wonderMatrix, deathByJob, survivalByJob, townSpeed,
            explorationVelocity, playerMultiRole, wonderBuildWindows, deathCountBySeason, townSizeVsWonder,
            playerDeathStreaks, explorationComparison, ghostTowns, constructionRatios, topDeadlyDays,
            playerSeasonLoyalty, wonderFirstDayBuckets, mapBuildingDiscoveries, deathCauseBySeason, mvpPlayers
        ));
    }
}
