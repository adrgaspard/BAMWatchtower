using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Auth.Data;
using BAMWatchtower.Modules.Auth.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace BAMWatchtower.Modules.Auth.Extensions;

public static class AdminEndpointsExtensions
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/admin")
            .WithTags("Admin")
            .RequireAuthorization(Roles.Admin);

        // GET /api/admin/users — list all users with their roles
        group.MapGet("/users", async (
            AuthDbContext db,
            UserManager<ApplicationUser> userManager) =>
        {
            var users = await db.Users.OrderBy(u => u.Email).ToListAsync();

            var dtos = new List<object>();
            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);
                dtos.Add(new
                {
                    user.Id,
                    user.Email,
                    user.DisplayName,
                    user.CreatedAt,
                    Roles = roles,
                });
            }
            return Results.Ok(dtos);
        });

        // PUT /api/admin/users/{id}/roles — replace all roles for a user
        group.MapPut("/users/{id:guid}/roles", async (
            Guid id,
            UpdateRolesRequest req,
            HttpContext httpContext,
            UserManager<ApplicationUser> userManager) =>
        {
            var user = await userManager.FindByIdAsync(id.ToString());
            if (user is null)
                return Results.NotFound();

            // Validate requested roles are valid known roles
            var validRoles = new HashSet<string> { Roles.Viewer, Roles.Editor, Roles.Admin };
            var requestedRoles = req.Roles.Distinct().ToList();
            if (requestedRoles.Any(r => !validRoles.Contains(r)))
                return Results.BadRequest(new { error = "Rôle(s) invalide(s)." });

            if (requestedRoles.Count == 0)
                return Results.BadRequest(new { error = "Au moins un rôle est requis." });

            // Prevent admin from removing their own ADMIN role (lockout prevention)
            var currentUserId = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId == id.ToString() && !requestedRoles.Contains(Roles.Admin))
                return Results.BadRequest(new { error = "Vous ne pouvez pas retirer votre propre rôle ADMIN." });

            var currentRoles = await userManager.GetRolesAsync(user);

            var toRemove = currentRoles.Except(requestedRoles).ToList();
            var toAdd    = requestedRoles.Except(currentRoles).ToList();

            if (toRemove.Count > 0)
            {
                var removeResult = await userManager.RemoveFromRolesAsync(user, toRemove);
                if (!removeResult.Succeeded)
                    return Results.Problem("Erreur lors de la suppression des rôles.");
            }

            if (toAdd.Count > 0)
            {
                var addResult = await userManager.AddToRolesAsync(user, toAdd);
                if (!addResult.Succeeded)
                    return Results.Problem("Erreur lors de l'ajout des rôles.");
            }

            return Results.NoContent();
        });

        return app;
    }
}

file record UpdateRolesRequest(List<string> Roles);
