namespace ArenaZone.Api.Domain;

public class Highlight
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Sport { get; set; } = string.Empty;
    public int? MatchId { get; set; }
    
    public Match? Match { get; set; }
}
