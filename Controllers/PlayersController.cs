using ArenaZone.Api.DTOs;
using ArenaZone.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaZone.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly ArenaZoneDbContext _context;

    public PlayersController(ArenaZoneDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<PlayerDto>>> GetPlayers(
        [FromQuery] int? teamId = null,
        [FromQuery] string? search = null)
    {
        try
        {
            var query = _context.Players.Include(p => p.Team).AsQueryable();

            if (teamId.HasValue)
            {
                query = query.Where(p => p.TeamId == teamId.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => 
                    p.FirstName.Contains(search) || 
                    p.LastName.Contains(search));
            }

            var players = await query
                .Select(p => new PlayerDto(
                    p.Id,
                    p.FirstName,
                    p.LastName,
                    p.Position,
                    p.Height,
                    p.Weight,
                    p.PhotoUrl,
                    p.Team.Name
                ))
                .Take(100)
                .ToListAsync();

            return Ok(players);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetPlayers: {ex.Message}");
            return Ok(new List<PlayerDto>());
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PlayerDetailDto>> GetPlayer(int id)
    {
        try
        {
            var player = await _context.Players
                .Include(p => p.Team)
                .ThenInclude(t => t.League)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (player == null)
            {
                return NotFound();
            }

            var playerDto = new PlayerDetailDto(
                player.Id,
                player.FirstName,
                player.LastName,
                player.Position,
                player.Height,
                player.Weight,
                player.PhotoUrl,
                new TeamDto(
                    player.Team.Id,
                    player.Team.Name,
                    player.Team.City,
                    player.Team.LogoUrl,
                    player.Team.League.Name,
                    player.Team.League.Sport
                )
            );

            return Ok(playerDto);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetPlayer: {ex.Message}");
            return NotFound();
        }
    }

    /// <summary>
    /// Update player photo URL
    /// </summary>
    [HttpPatch("{id}/photo")]
    public async Task<IActionResult> UpdatePlayerPhoto(int id, [FromBody] UpdateImageDto dto)
    {
        try
        {
            var player = await _context.Players.FindAsync(id);
            
            if (player == null)
            {
                return NotFound(new { error = "Player not found" });
            }

            player.PhotoUrl = dto.ImageUrl;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Player photo updated successfully", photoUrl = player.PhotoUrl });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating player photo: {ex.Message}");
            return StatusCode(500, new { error = "An error occurred while updating the player photo" });
        }
    }
}
