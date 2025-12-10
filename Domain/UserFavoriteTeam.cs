namespace ArenaZone.Api.Domain;

public class UserFavoriteTeam
{
    public int UserId { get; set; }
    public int TeamId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    
    public User User { get; set; } = null!;
    public Team Team { get; set; } = null!;
}
