namespace ArenaZone.Api.Domain;

public class League
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sport { get; set; } = string.Empty; // "NBA" or "Football"
    public string ExternalId { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    
    public ICollection<Team> Teams { get; set; } = new List<Team>();
}
