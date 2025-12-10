using ArenaZone.Api.DTOs;
using ArenaZone.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ArenaZone.Api.Services;

public class HighlightService : IHighlightService
{
    private readonly ArenaZoneDbContext _context;
    private readonly ILogger<HighlightService> _logger;

    public HighlightService(ArenaZoneDbContext context, ILogger<HighlightService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<HighlightDto>> GetHighlightsAsync(string range, string? sport)
    {
        var startDate = range switch
        {
            "day" => DateTime.UtcNow.AddDays(-1),
            "week" => DateTime.UtcNow.AddDays(-7),
            "month" => DateTime.UtcNow.AddMonths(-1),
            _ => DateTime.UtcNow.AddDays(-7)
        };

        var query = _context.Highlights
            .Where(h => h.Date >= startDate);

        if (!string.IsNullOrEmpty(sport))
        {
            query = query.Where(h => h.Sport == sport);
        }

        var highlights = await query
            .OrderByDescending(h => h.Date)
            .Select(h => new HighlightDto(
                h.Id,
                h.Title,
                h.VideoUrl,
                h.ThumbnailUrl,
                h.Date,
                h.Sport
            ))
            .ToListAsync();

        return highlights;
    }
}
