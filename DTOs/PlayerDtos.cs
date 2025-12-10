namespace ArenaZone.Api.DTOs;

public record PlayerDto(
    int Id,
    string FirstName,
    string LastName,
    string Position,
    string? Height,
    string? Weight,
    string? PhotoUrl,
    string TeamName
);

public record PlayerDetailDto(
    int Id,
    string FirstName,
    string LastName,
    string Position,
    string? Height,
    string? Weight,
    string? PhotoUrl,
    TeamDto Team
);
