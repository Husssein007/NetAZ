namespace ArenaZone.Api.Domain;

public class Player
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string ExternalId { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Height { get; set; }
    public string? Weight { get; set; }
    public string? PhotoUrl { get; set; }
    public int TeamId { get; set; }
    
    public Team Team { get; set; } = null!;
}
