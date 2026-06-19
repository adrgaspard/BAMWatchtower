namespace BAMWatchtower.Core.Common;

public interface ICurrentUser
{
    Guid?   Id            { get; }
    string? UserName      { get; }
    string? Email         { get; }
    bool    IsAuthenticated { get; }
    IReadOnlyList<string> Roles { get; }
    bool IsInRole(string role);
}
