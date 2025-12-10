using ArenaZone.Api.DTOs;
using ArenaZone.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArenaZone.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsController : ControllerBase
{
    private readonly ArenaZoneDbContext _context;

    public NewsController(ArenaZoneDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<NewsDto>>> GetNews(
        [FromQuery] int? leagueId = null,
        [FromQuery] string? q = null)
    {
        try
        {
            var query = _context.News.AsQueryable();

            if (leagueId.HasValue)
            {
                query = query.Where(n => n.LeagueId == leagueId.Value);
            }

            if (!string.IsNullOrEmpty(q))
            {
                query = query.Where(n => n.Title.Contains(q) || n.Description.Contains(q));
            }

            var news = await query
                .OrderByDescending(n => n.PublishedAt)
                .Take(50)
                .Select(n => new NewsDto(
                    n.Id,
                    n.Title,
                    n.Description,
                    n.Url,
                    n.ImageUrl,
                    n.PublishedAt
                ))
                .ToListAsync();

            return Ok(news);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetNews: {ex.Message}");
            return Ok(new List<NewsDto>());
        }
    }
}
