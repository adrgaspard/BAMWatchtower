using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Towns.Data;
using BAMWatchtower.Modules.Towns.Dtos;
using BAMWatchtower.Modules.Towns.Pipeline;
using BAMWatchtower.Modules.Towns.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BAMWatchtower.Modules.Towns.Extensions;

public static class TownsModuleExtensions
{
    public static IServiceCollection AddTownsDbContext(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TownsDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }

    public static IServiceCollection AddTownsModule(this IServiceCollection services, string connectionString)
    {
        services.AddTownsDbContext(connectionString);
        services.AddScoped<TownService>();

        services.AddHttpClient<GestHordesApiClient>();
        services.AddScoped<GestHordesDefinitionSyncService>();
        services.AddScoped<GestHordesTownSyncService>();

        // Pipeline components
        services.AddScoped<IRequestValidator<SyncTownRequest>, SyncTownRequestValidator>();
        services.AddScoped<LoggingFilter>();
        services.AddScoped<ValidationFilter<SyncTownRequest>>();

        return services;
    }
}
