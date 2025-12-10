namespace ArenaZone.Api.DTOs;

public record TeamDto(
    int Id,
    string Name,
    string City,
    string LogoUrl,
    string League,
    string Sport
);

public record TeamDetailDto(
    int Id,
    string Name,
    string City,
    string LogoUrl,
    string League,
    string Sport,
    List<PlayerDto> Players
);
