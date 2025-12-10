using ArenaZone.Api.DTOs;
using ArenaZone.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaZone.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatchesController : ControllerBase
{
    private readonly ArenaZoneDbContext _context;

    public MatchesController(ArenaZoneDbContext context)
    {
        _context = context;
    }

    [HttpGet("today")]
    public async Task<ActionResult<List<MatchDto>>> GetTodayMatches([FromQuery] string? sport = null)
    {
        try
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            var query = _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.League)
                .Where(m => m.Date >= today && m.Date < tomorrow);

            if (!string.IsNullOrEmpty(sport))
            {
                query = query.Where(m => m.League.Sport == sport);
            }

            var matches = await query
                .Select(m => new MatchDto(
                    m.Id,
                    m.Date,
                    m.HomeTeam.Name,
                    m.AwayTeam.Name,
                    m.HomeScore,
                    m.AwayScore,
                    m.Status,
                    m.League.Name,
                    m.League.Sport
                ))
                .OrderBy(m => m.Date)
                .ToListAsync();

            return Ok(matches);
        }
        catch (Exception ex)
        {
            // Log l'erreur mais retourne une liste vide au lieu de crasher
            Console.WriteLine($"Error in GetTodayMatches: {ex.Message}");
            return Ok(new List<MatchDto>());
        }
    }

    [HttpGet("week")]
    public async Task<ActionResult<List<MatchDto>>> GetWeekMatches([FromQuery] string? sport = null)
    {
        try
        {
            var today = DateTime.UtcNow.Date;
            var nextWeek = today.AddDays(7);

            var query = _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.League)
                .Where(m => m.Date >= today && m.Date < nextWeek);

            if (!string.IsNullOrEmpty(sport))
            {
                query = query.Where(m => m.League.Sport == sport);
            }

            var matches = await query
                .Select(m => new MatchDto(
                    m.Id,
                    m.Date,
                    m.HomeTeam.Name,
                    m.AwayTeam.Name,
                    m.HomeScore,
                    m.AwayScore,
                    m.Status,
                    m.League.Name,
                    m.League.Sport
                ))
                .OrderBy(m => m.Date)
                .ToListAsync();

            return Ok(matches);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetWeekMatches: {ex.Message}");
            return Ok(new List<MatchDto>());
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MatchDto>> GetMatch(int id)
    {
        try
        {
            var match = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .Include(m => m.League)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (match == null)
            {
                return NotFound();
            }

            var matchDto = new MatchDto(
                match.Id,
                match.Date,
                match.HomeTeam.Name,
                match.AwayTeam.Name,
                match.HomeScore,
                match.AwayScore,
                match.Status,
                match.League.Name,
                match.League.Sport
            );

            return Ok(matchDto);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetMatch: {ex.Message}");
            return NotFound();
        }
    }
}
