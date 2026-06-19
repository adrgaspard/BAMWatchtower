namespace BAMWatchtower.Modules.Towns.Domain;

public class Player
{
    public int Id { get; set; }
    public string Pseudo { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTimeOffset LastSyncedAt { get; set; }
}
