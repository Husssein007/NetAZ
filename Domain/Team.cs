namespace ArenaZone.Api.Domain;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public int LeagueId { get; set; }
    
    public League League { get; set; } = null!;
    public ICollection<Player> Players { get; set; } = new List<Player>();
}
