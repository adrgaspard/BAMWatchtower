using System.Text.Json;
using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Towns.Data;
using BAMWatchtower.Modules.Towns.Domain;
using Microsoft.EntityFrameworkCore;

namespace BAMWatchtower.Modules.Towns.Services;

public class GestHordesTownSyncService
{
    private readonly TownsDbContext _db;
    private readonly GestHordesApiClient _api;

    public GestHordesTownSyncService(TownsDbContext db, GestHordesApiClient api)
    {
        _db = db;
        _api = api;
    }

    public async Task<Result> SyncAsync(int myHordesTownId, CancellationToken ct = default)
    {
        try
        {
            var citizensTask = _api.GetCitizensAsync(myHordesTownId, ct);
            var journalTask = _api.GetJournalAsync(myHordesTownId, ct);
            var mapTask = _api.GetMapAsync(myHordesTownId, ct);

            using var citizensDoc = await citizensTask;
            using var journalDoc = await journalTask;
            using var mapDoc = await mapTask;

            var town = await SyncTownInfoAsync(myHordesTownId, journalDoc, mapDoc, ct);
            await SyncPlayersAndCitizensAsync(myHordesTownId, citizensDoc, mapDoc, journalDoc, ct);
            await SyncConstructionsAsync(myHordesTownId, journalDoc, ct);
            await SyncMapBuildingsAsync(myHordesTownId, mapDoc, ct);

            town.LastSyncedAt = DateTimeOffset.UtcNow;
            await _db.SaveChangesAsync(ct);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(Error.Unexpected("SyncTownData", ex.Message));
        }
    }

    // ──────────────── Town info ────────────────

    private async Task<Town> SyncTownInfoAsync(int townId, JsonDocument journalDoc, JsonDocument mapDoc, CancellationToken ct)
    {
        var generalInfo = journalDoc.RootElement.GetProperty("data")
            .GetProperty("general_info");

        var ville = generalInfo.GetProperty("ville");
        var name = ville.GetProperty("nom").GetString() ?? string.Empty;
        var day = ville.GetProperty("jour").GetInt32();
        var width = ville.TryGetProperty("width", out var w) ? w.GetInt32() : (int?)null;
        var height = ville.TryGetProperty("height", out var h) ? h.GetInt32() : (int?)null;
        var season = ville.TryGetProperty("saison", out var s) ? s.GetInt32() : 0;

        var isDevastated = ville.TryGetProperty("devast", out var dv) && dv.GetBoolean();
        isDevastated = isDevastated || JournalDeclaresDevastated(journalDoc);

        var stats = mapDoc.RootElement.GetProperty("data")
            .GetProperty("carte")
            .GetProperty("statistiques");

        var pctMap = stats.GetProperty("pct_map");
        var discoveredMax = pctMap.GetProperty("decouverte").GetProperty("99").GetInt32();
        var totalMax = pctMap.GetProperty("total").GetProperty("99").GetInt32();
        var explorationPercent = totalMax > 0 ? (double)discoveredMax / totalMax * 100 : (double?)null;

        var town = await _db.Towns.FindAsync([townId], ct);

        if (town is null)
        {
            town = new Town { MyHordesTownId = townId };
            _db.Towns.Add(town);
        }

        town.Name = name;
        town.Season = season;
        town.Day = day;
        town.Size = width ?? height;
        town.Status = TownStatus.Finished;
        town.ExploredCells = discoveredMax;
        town.ExplorationPercent = explorationPercent;
        town.LastSyncedAt = DateTimeOffset.UtcNow;

        return town;
    }

    private static bool JournalDeclaresDevastated(JsonDocument journalDoc)
    {
        var journal = journalDoc.RootElement.GetProperty("data").GetProperty("journal");
        if (!journal.TryGetProperty("list_journal", out var listJournal))
            return false;

        var entries = listJournal.EnumerateArray().ToList();
        if (entries.Count == 0)
            return false;

        var last = entries[^1];
        var content = last.TryGetProperty("content", out var c) ? c.GetString() ?? string.Empty : string.Empty;
        return content.Contains("Cette ville est morte", StringComparison.OrdinalIgnoreCase)
            || content.Contains("portes de la ville", StringComparison.OrdinalIgnoreCase);
    }

    // ──────────────── Citizens ────────────────

    private async Task SyncPlayersAndCitizensAsync(int townId, JsonDocument citizensDoc,
        JsonDocument mapDoc, JsonDocument journalDoc, CancellationToken ct)
    {
        var jobByPlayerId = BuildJobMap(citizensDoc, mapDoc);
        var deathByPseudo = BuildDeathMap(journalDoc);

        var citoyens = citizensDoc.RootElement.GetProperty("data").GetProperty("citoyens");

        var allCitizens = new List<(JsonElement Entry, bool IsAlive)>();

        if (citoyens.TryGetProperty("citoyens_vie", out var alive))
            foreach (var c in alive.EnumerateArray())
                allCitizens.Add((c, true));

        if (citoyens.TryGetProperty("citoyens_mort", out var dead))
            foreach (var c in dead.EnumerateArray())
                allCitizens.Add((c, false));

        var processedPlayerIds = new HashSet<int>();

        foreach (var (entry, isAlive) in allCitizens)
        {
            var citoyen = entry.GetProperty("citoyen");
            var playerId = citoyen.GetProperty("id_my_hordes").GetInt32();
            var pseudo = citoyen.GetProperty("pseudo").GetString() ?? string.Empty;
            var avatar = citoyen.TryGetProperty("avatar", out var av)
                ? av.GetString()
                : null;
            var isBanished = entry.TryGetProperty("ban", out var ban) && ban.GetBoolean();

            if (!processedPlayerIds.Add(playerId))
                continue;

            var player = await _db.Players.FindAsync([playerId], ct);
            if (player is null)
            {
                player = new Player { Id = playerId };
                _db.Players.Add(player);
            }
            player.Pseudo = pseudo;
            player.AvatarUrl = avatar;
            player.LastSyncedAt = DateTimeOffset.UtcNow;

            var citizen = await _db.TownCitizens
                .FirstOrDefaultAsync(c => c.TownId == townId && c.PlayerId == playerId, ct);

            if (citizen is null)
            {
                citizen = new TownCitizen { TownId = townId, PlayerId = playerId };
                _db.TownCitizens.Add(citizen);
            }

            citizen.IsBanished = isBanished;
            citizen.LastSyncedAt = DateTimeOffset.UtcNow;

            if (jobByPlayerId.TryGetValue(playerId, out var job))
                citizen.Job = job;

            if (!isAlive && deathByPseudo.TryGetValue(pseudo, out var deathInfo))
            {
                citizen.DeathDay = deathInfo.Day;
                citizen.DeathType = deathInfo.Type;
            }
        }
    }

    private static Dictionary<int, JobType> BuildJobMap(JsonDocument citizensDoc, JsonDocument mapDoc)
    {
        var map = new Dictionary<int, JobType>();

        // Extract jobs from citoyens endpoint (available for all citizens, alive or dead)
        var citoyens = citizensDoc.RootElement.GetProperty("data").GetProperty("citoyens");
        void ExtractJobsFromCitizenList(JsonElement list)
        {
            foreach (var c in list.EnumerateArray())
            {
                var playerId = c.GetProperty("citoyen").GetProperty("id_my_hordes").GetInt32();
                if (c.TryGetProperty("job", out var job) && job.TryGetProperty("id", out var jobId))
                {
                    map[playerId] = (JobType)jobId.GetInt32();
                }
            }
        }

        if (citoyens.TryGetProperty("citoyens_vie", out var alive))
            ExtractJobsFromCitizenList(alive);
        if (citoyens.TryGetProperty("citoyens_mort", out var dead))
            ExtractJobsFromCitizenList(dead);

        // Supplement with carte data (citizens outside, may have different/more recent job)
        var carte = mapDoc.RootElement.GetProperty("data").GetProperty("carte");
        if (carte.TryGetProperty("citoyens", out var carteCitoyens))
        {
            void ExtractJobsFromCarte(JsonElement list)
            {
                foreach (var c in list.EnumerateArray())
                {
                    var playerId = c.GetProperty("citoyen").GetProperty("id_my_hordes").GetInt32();
                    if (c.TryGetProperty("job_id", out var jobId))
                    {
                        map[playerId] = (JobType)jobId.GetInt32();
                    }
                }
            }

            if (carteCitoyens.TryGetProperty("citoyens_dehors", out var outside))
                ExtractJobsFromCarte(outside);
            if (carteCitoyens.TryGetProperty("citoyens_dedans", out var inside))
                ExtractJobsFromCarte(inside);
        }

        return map;
    }

    private static Dictionary<string, (int Day, DeathType Type)> BuildDeathMap(JsonDocument journalDoc)
    {
        var map = new Dictionary<string, (int, DeathType)>();
        var journal = journalDoc.RootElement.GetProperty("data").GetProperty("journal");

        if (!journal.TryGetProperty("memorial", out var memorial))
            return map;

        foreach (var m in memorial.EnumerateArray())
        {
            var pseudo = m.GetProperty("pseudo").GetString() ?? string.Empty;
            var day = m.GetProperty("death_day").GetInt32();
            var typeId = m.GetProperty("death_type_id").GetInt32();
            var type = Enum.IsDefined(typeof(DeathType), typeId) ? (DeathType)typeId : DeathType.Unknown;
            map[pseudo] = (day, type);
        }

        return map;
    }

    // ──────────────── Constructions ────────────────

    private async Task SyncConstructionsAsync(int townId, JsonDocument journalDoc, CancellationToken ct)
    {
        var journal = journalDoc.RootElement.GetProperty("data").GetProperty("journal");

        if (!journal.TryGetProperty("chantiers_list", out var chantiersList))
            return;

        var existing = await _db.TownConstructions
            .Where(c => c.TownId == townId)
            .ToListAsync(ct);

        _db.TownConstructions.RemoveRange(existing);

        foreach (var dayProp in chantiersList.EnumerateObject())
        {
            var day = int.Parse(dayProp.Name);
            foreach (var chantier in dayProp.Value.EnumerateArray())
            {
                var chantierId = chantier.GetProperty("chantier_id").GetInt32();
                _db.TownConstructions.Add(new TownConstruction
                {
                    Id = Guid.NewGuid(),
                    TownId = townId,
                    ConstructionDefinitionId = chantierId,
                    Day = day
                });
            }
        }
    }

    // ──────────────── Map buildings ────────────────

    private async Task SyncMapBuildingsAsync(int townId, JsonDocument mapDoc, CancellationToken ct)
    {
        var carte = mapDoc.RootElement.GetProperty("data").GetProperty("carte");
        if (!carte.TryGetProperty("zones", out var zones))
            return;

        var existing = await _db.TownMapBuildings
            .Where(m => m.TownId == townId)
            .ToListAsync(ct);

        _db.TownMapBuildings.RemoveRange(existing);

        foreach (var zone in zones.EnumerateObject())
        {
            var cell = zone.Value;
            var batId = cell.TryGetProperty("bat_id", out var b) && b.ValueKind == JsonValueKind.Number
                ? (int?)b.GetInt32()
                : null;

            var hypId = cell.TryGetProperty("bat_hypothese_id", out var h) && h.ValueKind == JsonValueKind.Number
                ? (int?)h.GetInt32()
                : null;

            var definitionId = batId switch
            {
                null => hypId,
                -1 => null,
                _ => batId
            };

            if (definitionId is null)
                continue;

            var dig = cell.TryGetProperty("dig", out var dg) && dg.ValueKind == JsonValueKind.Number
                ? dg.GetInt32()
                : 0;

            var x = cell.GetProperty("x").GetInt32();
            var y = cell.GetProperty("y").GetInt32();

            _db.TownMapBuildings.Add(new TownMapBuilding
            {
                Id = Guid.NewGuid(),
                TownId = townId,
                X = x,
                Y = y,
                DefinitionId = definitionId.Value,
                RemainingDigs = dig
            });
        }
    }
}
