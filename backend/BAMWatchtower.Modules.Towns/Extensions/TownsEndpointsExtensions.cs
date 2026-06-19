using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Towns.Dtos;
using BAMWatchtower.Modules.Towns.Domain;
using BAMWatchtower.Modules.Towns.Services;
using BAMWatchtower.Modules.Towns.Pipeline;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BAMWatchtower.Modules.Towns.Extensions;

public static class TownsEndpointsExtensions
{
    public static IEndpointRouteBuilder MapTownsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/towns").WithTags("Towns");

        group.MapGet("/", async (TownService service, CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(ct);
            return result.Match(
                onSuccess: towns => Results.Ok(ApiResponse<List<TownListItem>>.Ok(towns)),
                onFailure: error => Results.Json(ApiResponse<List<TownListItem>>.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        group.MapGet("/{id:int}", async (int id, TownService service, CancellationToken ct) =>
        {
            var result = await service.GetByIdAsync(id, ct);
            return result.Match(
                onSuccess: town => Results.Ok(ApiResponse<TownResponse>.Ok(town)),
                onFailure: error => error.Code.EndsWith(".NotFound")
                    ? Results.NotFound(ApiResponse<TownResponse>.Fail(error.Message))
                    : Results.Json(ApiResponse<TownResponse>.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        group.MapPatch("/{id:int}/status", async (int id, UpdateTownStatusRequest request, TownService service, CancellationToken ct) =>
        {
            var result = await service.UpdateStatusAsync(id, request, ct);
            return result.Match(
                onSuccess: () => Results.Ok(ApiResponse.Ok("Status updated")),
                onFailure: error => error.Code switch
                {
                    "Auth.Forbidden" => Results.Json(ApiResponse.Fail(error.Message), statusCode: 403),
                    _ when error.Code.EndsWith(".NotFound") => Results.NotFound(ApiResponse.Fail(error.Message)),
                    _ => Results.Json(ApiResponse.Fail(error.Message), statusCode: 500)
                });
        })
        .RequireAuthorization()
        .AddEndpointFilter<LoggingFilter>();

        group.MapGet("/stats", async (TownService service, CancellationToken ct) =>
        {
            var result = await service.GetStatsAsync(ct);
            return result.Match(
                onSuccess: stats => Results.Ok(ApiResponse<DashboardStats>.Ok(stats)),
                onFailure: error => Results.Json(ApiResponse<DashboardStats>.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        group.MapPost("/sync/{id:int}", async (int id, GestHordesTownSyncService sync, CancellationToken ct) =>
        {
            if (id <= 0)
                return Results.BadRequest(ApiResponse.Fail("Id must be greater than 0"));

            var result = await sync.SyncAsync(id, ct);
            return result.Match(
                onSuccess: () => Results.Ok(ApiResponse.Ok("Town synced successfully")),
                onFailure: error => Results.Json(ApiResponse.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        group.MapGet("/active", async (TownService service, CancellationToken ct) =>
        {
            var result = await service.GetActiveTownAsync(ct);
            return result.Match(
                onSuccess: town => Results.Ok(ApiResponse<ActiveTownResponse?>.Ok(town)),
                onFailure: error => Results.Json(ApiResponse<ActiveTownResponse?>.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        group.MapGet("/performance", async (TownService service, CancellationToken ct) =>
        {
            var result = await service.GetPerformanceAsync(ct);
            return result.Match(
                onSuccess: p => Results.Ok(ApiResponse<PerformanceResponse>.Ok(p)),
                onFailure: error => Results.Json(ApiResponse<PerformanceResponse>.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        group.MapGet("/demo-stats", async (TownService service, CancellationToken ct) =>
        {
            var result = await service.GetDemoStatsAsync(ct);
            return result.Match(
                onSuccess: d => Results.Ok(ApiResponse<DemoStatsResponse>.Ok(d)),
                onFailure: error => Results.Json(ApiResponse<DemoStatsResponse>.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        group.MapPost("/sync/definitions", async (GestHordesDefinitionSyncService sync, CancellationToken ct) =>
        {
            var result = await sync.SyncAsync(ct);
            return result.Match(
                onSuccess: () => Results.Ok(ApiResponse.Ok("Definitions synced successfully")),
                onFailure: error => Results.Json(ApiResponse.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        return app;
    }

    public static IEndpointRouteBuilder MapPlayersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/players").WithTags("Players");

        group.MapGet("/stats", async (TownService service, CancellationToken ct) =>
        {
            var result = await service.GetPlayersOverviewAsync(ct);
            return result.Match(
                onSuccess: p => Results.Ok(ApiResponse<PlayersOverviewResponse>.Ok(p)),
                onFailure: error => Results.Json(ApiResponse<PlayersOverviewResponse>.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        group.MapGet("/{id:int}", async (int id, TownService service, CancellationToken ct) =>
        {
            var result = await service.GetPlayerDetailAsync(id, ct);
            return result.Match(
                onSuccess: p => Results.Ok(ApiResponse<PlayerDetailResponse>.Ok(p)),
                onFailure: error => error.Code.EndsWith(".NotFound")
                    ? Results.NotFound(ApiResponse<PlayerDetailResponse>.Fail(error.Message))
                    : Results.Json(ApiResponse<PlayerDetailResponse>.Fail(error.Message), statusCode: 500));
        })
        .AddEndpointFilter<LoggingFilter>();

        return app;
    }
}
