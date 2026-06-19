using BAMWatchtower.Modules.Auth.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;

namespace BAMWatchtower.Modules.Auth.Extensions;

public static class AuthEndpointsExtensions
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        // POST /api/auth/register — creates user and assigns the VIEWER role by default
        group.MapPost("/register", async (
            RegisterRequest req,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = new ApplicationUser
            {
                UserName    = req.Email,
                Email       = req.Email,
                DisplayName = req.DisplayName?.Trim() ?? req.Email,
            };

            var result = await userManager.CreateAsync(user, req.Password);
            if (!result.Succeeded)
                // Return generic validation errors without leaking internal details
                return Results.ValidationProblem(result.Errors.ToDictionary(
                    e => e.Code, e => new[] { e.Description }));

            await userManager.AddToRoleAsync(user, Core.Common.Roles.Viewer);
            return Results.Ok(ToUserDto(user, [Core.Common.Roles.Viewer]));
        });

        // POST /api/auth/login — returns a session cookie on success
        group.MapPost("/login", async (
            LoginRequest req,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager) =>
        {
            // Vague error intentionally — prevents user enumeration
            const string genericError = "Email ou mot de passe incorrect.";

            var user = await userManager.FindByEmailAsync(req.Email);
            if (user is null)
                return Results.Problem(genericError, statusCode: StatusCodes.Status401Unauthorized);

            var result = await signInManager.PasswordSignInAsync(
                user, req.Password,
                isPersistent: req.RememberMe,
                lockoutOnFailure: true);

            if (result.IsLockedOut)
                return Results.Problem(
                    "Compte temporairement verrouillé suite à trop de tentatives. Réessayez dans 15 minutes.",
                    statusCode: StatusCodes.Status429TooManyRequests);

            if (!result.Succeeded)
                return Results.Problem(genericError, statusCode: StatusCodes.Status401Unauthorized);

            var roles = await userManager.GetRolesAsync(user);
            return Results.Ok(ToUserDto(user, roles));
        });

        // POST /api/auth/logout
        group.MapPost("/logout", async (SignInManager<ApplicationUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Ok();
        }).RequireAuthorization();

        // GET /api/auth/me — current user info with roles
        group.MapGet("/me", async (
            HttpContext httpContext,
            UserManager<ApplicationUser> userManager) =>
        {
            if (httpContext.User?.Identity?.IsAuthenticated != true)
                return Results.Unauthorized();

            var user = await userManager.GetUserAsync(httpContext.User);
            if (user is null) return Results.Unauthorized();

            var roles = await userManager.GetRolesAsync(user);
            return Results.Ok(ToUserDto(user, roles));
        }).RequireAuthorization();

        return app;
    }

    internal static object ToUserDto(ApplicationUser user, IList<string> roles) => new
    {
        user.Id,
        user.Email,
        user.UserName,
        user.DisplayName,
        Roles = roles,
    };
}

file record RegisterRequest(string Email, string Password, string? DisplayName);
file record LoginRequest(string Email, string Password, bool RememberMe = false);
