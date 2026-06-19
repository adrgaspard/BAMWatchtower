namespace BAMWatchtower.Core.Common;

/// <summary>
/// String constants for the application's role names.
/// Used in policies, endpoint authorization, and ICurrentUser.IsInRole().
/// The corresponding IdentityRole entities are created in ApplicationRole.
/// </summary>
public static class Roles
{
    public const string Viewer = "VIEWER";
    public const string Editor = "EDITOR";
    public const string Admin  = "ADMIN";
}
