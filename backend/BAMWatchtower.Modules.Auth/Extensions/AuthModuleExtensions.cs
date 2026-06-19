using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Auth.Data;
using BAMWatchtower.Modules.Auth.Domain;
using BAMWatchtower.Modules.Auth.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BAMWatchtower.Modules.Auth.Extensions;

public static class AuthModuleExtensions
{
    /// <summary>
    /// Registers only the DbContext — use this in the Migrator (no ASP.NET Core runtime needed).
    /// </summary>
    public static IServiceCollection AddAuthDbContext(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AuthDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }

    /// <summary>
    /// Registers the full Auth module: Identity (with SignInManager + cookies), policies, ICurrentUser.
    /// Use this in the Host only.
    /// </summary>
    public static IServiceCollection AddAuthModule(this IServiceCollection services, string connectionString)
    {
        services.AddAuthDbContext(connectionString);

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                // Password policy
                options.Password.RequireDigit           = true;
                options.Password.RequiredLength         = 8;
                options.Password.RequireUppercase       = true;
                options.Password.RequireLowercase       = true;
                options.Password.RequireNonAlphanumeric = false;

                // No email confirmation required (dev mode — NoOpEmailSender)
                options.SignIn.RequireConfirmedEmail = false;

                // Account lockout after 5 failed attempts for 15 minutes
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers      = true;
            })
            .AddEntityFrameworkStores<AuthDbContext>()
            .AddDefaultTokenProviders();

        // Configure the Identity cookie: HttpOnly, SameSite=Lax, return 401/403 instead of redirects
        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name     = "bam-watchtower-auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            // Return proper HTTP status codes for API clients instead of redirecting
            options.Events.OnRedirectToLogin = ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };
            options.Events.OnRedirectToAccessDenied = ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });

        // Authorization policies — each role includes permissions of roles below it
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Roles.Viewer, p => p.RequireRole(Roles.Viewer, Roles.Editor, Roles.Admin));
            options.AddPolicy(Roles.Editor, p => p.RequireRole(Roles.Editor, Roles.Admin));
            options.AddPolicy(Roles.Admin,  p => p.RequireRole(Roles.Admin));
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }
}
