namespace ArenaZone.Api.DTOs;

public record NewsDto(
    int Id,
    string Title,
    string Description,
    string Url,
    string ImageUrl,
    DateTime PublishedAt
);
