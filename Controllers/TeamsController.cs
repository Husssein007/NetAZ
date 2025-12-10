using ArenaZone.Api.DTOs;
using ArenaZone.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaZone.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly ArenaZoneDbContext _context;

    public TeamsController(ArenaZoneDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<TeamDto>>> GetTeams([FromQuery] string? sport = null)
    {
        try
        {
            var query = _context.Teams.Include(t => t.League).AsQueryable();

            if (!string.IsNullOrEmpty(sport))
            {
                query = query.Where(t => t.League.Sport == sport);
            }

            var teams = await query
                .Select(t => new TeamDto(
                    t.Id,
                    t.Name,
                    t.City,
                    t.LogoUrl,
                    t.League.Name,
                    t.League.Sport
                ))
                .ToListAsync();

            return Ok(teams);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetTeams: {ex.Message}");
            return Ok(new List<TeamDto>());
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TeamDetailDto>> GetTeam(int id)
    {
        try
        {
            var team = await _context.Teams
                .Include(t => t.League)
                .Include(t => t.Players)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (team == null)
            {
                return NotFound();
            }

            var teamDto = new TeamDetailDto(
                team.Id,
                team.Name,
                team.City,
                team.LogoUrl,
                team.League.Name,
                team.League.Sport,
                team.Players.Select(p => new PlayerDto(
                    p.Id,
                    p.FirstName,
                    p.LastName,
                    p.Position,
                    p.Height,
                    p.Weight,
                    p.PhotoUrl,
                    team.Name
                )).ToList()
            );

            return Ok(teamDto);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetTeam: {ex.Message}");
            return NotFound();
        }
    }

    /// <summary>
    /// Update team logo URL
    /// </summary>
    [HttpPatch("{id}/logo")]
    public async Task<IActionResult> UpdateTeamLogo(int id, [FromBody] UpdateImageDto dto)
    {
        try
        {
            var team = await _context.Teams.FindAsync(id);
            
            if (team == null)
            {
                return NotFound(new { error = "Team not found" });
            }

            team.LogoUrl = dto.ImageUrl;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Team logo updated successfully", logoUrl = team.LogoUrl });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating team logo: {ex.Message}");
            return StatusCode(500, new { error = "An error occurred while updating the team logo" });
        }
    }
}
