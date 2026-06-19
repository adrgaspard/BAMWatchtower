using System.Text.Json;
using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Towns.Data;
using BAMWatchtower.Modules.Towns.Domain;
using Microsoft.EntityFrameworkCore;

namespace BAMWatchtower.Modules.Towns.Services;

public class GestHordesDefinitionSyncService
{
    private static readonly HashSet<int> WonderIds = [123, 126, 129, 130, 132, 159];

    private readonly TownsDbContext _db;
    private readonly GestHordesApiClient _api;

    public GestHordesDefinitionSyncService(TownsDbContext db, GestHordesApiClient api)
    {
        _db = db;
        _api = api;
    }

    public async Task<Result> SyncAsync(CancellationToken ct = default)
    {
        try
        {
            using var doc = await _api.GetPrototypeAllAsync(ct);
            var data = doc.RootElement.GetProperty("data");

            if (data.TryGetProperty("bats", out var bats))
                await SyncMapBuildingDefinitionsAsync(bats, ct);

            if (data.TryGetProperty("chantiers", out var chantiers))
                await SyncConstructionDefinitionsAsync(chantiers, ct);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(Error.Unexpected("SyncDefinitions", ex.Message));
        }
    }

    private async Task SyncMapBuildingDefinitionsAsync(JsonElement bats, CancellationToken ct)
    {
        foreach (var bat in bats.EnumerateArray())
        {
            var id = bat.GetProperty("id").GetInt32();
            var def = await _db.MapBuildingDefinitions.FindAsync([id], ct);

            if (def is null)
            {
                def = new MapBuildingDefinition { Id = id };
                _db.MapBuildingDefinitions.Add(def);
            }

            def.Name = bat.GetProperty("nom").GetString() ?? string.Empty;
            def.Description = bat.GetProperty("description").GetString() ?? string.Empty;
            def.Icon = bat.GetProperty("icon").GetString() ?? string.Empty;
            def.MinDistance = bat.GetProperty("km_min").GetInt32();
            def.MaxDistance = bat.GetProperty("km_max").GetInt32();
            def.MaxCampers = bat.GetProperty("max_campeur").GetInt32();
            def.CampingBonus = bat.GetProperty("bonus_camping").GetInt32();
            def.IsExplorable = bat.GetProperty("explorable").GetBoolean();
            def.IsActive = bat.GetProperty("actif").GetBoolean();
            def.LastSyncedAt = DateTimeOffset.UtcNow;
        }
    }

    private async Task SyncConstructionDefinitionsAsync(JsonElement chantiers, CancellationToken ct)
    {
        foreach (var entry in chantiers.EnumerateArray())
        {
            var id = entry.GetProperty("id").GetInt32();
            var def = await _db.ConstructionDefinitions.FindAsync([id], ct);

            if (def is null)
            {
                def = new ConstructionDefinition { Id = id };
                _db.ConstructionDefinitions.Add(def);
            }

            def.Name = entry.GetProperty("nom").GetString() ?? string.Empty;
            def.Icon = entry.GetProperty("icon").GetString() ?? string.Empty;
            def.MaxLevel = entry.TryGetProperty("level_max", out var lvl) ? lvl.GetInt32() : 0;
            def.IsWonder = WonderIds.Contains(id);
            def.LastSyncedAt = DateTimeOffset.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
    }
}
