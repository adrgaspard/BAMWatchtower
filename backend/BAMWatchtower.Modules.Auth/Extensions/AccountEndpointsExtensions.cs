using BAMWatchtower.Modules.Auth.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;

namespace BAMWatchtower.Modules.Auth.Extensions;

public static class AccountEndpointsExtensions
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/account")
            .WithTags("Account")
            .RequireAuthorization();

        // GET /api/account/profile
        group.MapGet("/profile", async (
            HttpContext httpContext,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = await userManager.GetUserAsync(httpContext.User);
            if (user is null) return Results.Unauthorized();

            var roles = await userManager.GetRolesAsync(user);
            return Results.Ok(AuthEndpointsExtensions.ToUserDto(user, roles));
        });

        // PUT /api/account/profile — update display name
        group.MapPut("/profile", async (
            UpdateProfileRequest req,
            HttpContext httpContext,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = await userManager.GetUserAsync(httpContext.User);
            if (user is null) return Results.Unauthorized();

            user.DisplayName = req.DisplayName.Trim();
            var result = await userManager.UpdateAsync(user);

            return result.Succeeded
                ? Results.NoContent()
                : Results.ValidationProblem(result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description }));
        });

        // POST /api/account/change-password — requires current password verification
        group.MapPost("/change-password", async (
            ChangePasswordRequest req,
            HttpContext httpContext,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = await userManager.GetUserAsync(httpContext.User);
            if (user is null) return Results.Unauthorized();

            var result = await userManager.ChangePasswordAsync(user, req.CurrentPassword, req.NewPassword);
            return result.Succeeded
                ? Results.NoContent()
                : Results.ValidationProblem(result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description }));
        });

        return app;
    }
}

file record UpdateProfileRequest(string DisplayName);
file record ChangePasswordRequest(string CurrentPassword, string NewPassword);
