namespace ArenaZone.Api.DTOs;

public record HighlightDto(
    int Id,
    string Title,
    string VideoUrl,
    string ThumbnailUrl,
    DateTime Date,
    string Sport
);
