using ArenaZone.Api.DTOs;

namespace ArenaZone.Api.Services;

public interface IHighlightService
{
    Task<List<HighlightDto>> GetHighlightsAsync(string range, string? sport);
}
