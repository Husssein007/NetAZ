namespace ArenaZone.Api.Domain;

public class Match
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int HomeTeamId { get; set; }
    public int AwayTeamId { get; set; }
    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public string Status { get; set; } = string.Empty; // "scheduled", "live", "finished"
    public int LeagueId { get; set; }
    
    public Team HomeTeam { get; set; } = null!;
    public Team AwayTeam { get; set; } = null!;
    public League League { get; set; } = null!;
}
