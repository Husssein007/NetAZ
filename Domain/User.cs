namespace ArenaZone.Api.Domain;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<UserFavoriteTeam> FavoriteTeams { get; set; } = new List<UserFavoriteTeam>();
    public ICollection<UserFavoritePlayer> FavoritePlayers { get; set; } = new List<UserFavoritePlayer>();
}
