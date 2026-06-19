using BAMWatchtower.Modules.Towns.Domain;

namespace BAMWatchtower.Modules.Towns.Dtos;

public record SyncTownRequest(int GestHordesTownId);

public record UpdateTownStatusRequest(int TownId, TownStatus Status);

public record TownResponse(
    int MyHordesTownId,
    string Name,
    int Season,
    int Day,
    TownStatus Status,
    int? Size,
    int ExploredCells,
    double? ExplorationPercent,
    DateTimeOffset LastSyncedAt,
    List<TownCitizenResponse> Citizens,
    List<TownConstructionResponse> Constructions,
    List<TownMapBuildingResponse> MapBuildings
);

public record TownCitizenResponse(
    Guid Id,
    int TownId,
    int PlayerId,
    string PlayerPseudo,
    JobType Job,
    int? DeathDay,
    DeathType? DeathType,
    bool IsBanished
);

public record TownConstructionResponse(
    Guid Id,
    int TownId,
    int ConstructionDefinitionId,
    string ConstructionDefinitionName,
    string ConstructionDefinitionIcon,
    bool IsWonder,
    int Day
);

public record TownMapBuildingResponse(
    Guid Id,
    int TownId,
    int X,
    int Y,
    int DefinitionId,
    string DefinitionName,
    string DefinitionDescription,
    string DefinitionIcon,
    int DefinitionMinDistance,
    int DefinitionMaxDistance,
    int RemainingDigs
);

public record TownListItem(
    int MyHordesTownId,
    string Name,
    int Season,
    int Day,
    TownStatus Status,
    int? Size,
    double? ExplorationPercent,
    int CitizenCount,
    int ConstructionCount,
    int MapBuildingCount,
    DateTimeOffset LastSyncedAt
);
