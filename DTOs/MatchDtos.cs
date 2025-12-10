namespace ArenaZone.Api.DTOs;

public record MatchDto(
    int Id,
    DateTime Date,
    string HomeTeam,
    string AwayTeam,
    int? HomeScore,
    int? AwayScore,
    string Status,
    string League,
    string Sport
);
