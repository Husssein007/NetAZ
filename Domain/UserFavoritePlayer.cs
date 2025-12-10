namespace ArenaZone.Api.Domain;

public class UserFavoritePlayer
{
    public int UserId { get; set; }
    public int PlayerId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    
    public User User { get; set; } = null!;
    public Player Player { get; set; } = null!;
}
