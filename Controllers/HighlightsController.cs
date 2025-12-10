using ArenaZone.Api.DTOs;
using ArenaZone.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArenaZone.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HighlightsController : ControllerBase
{
    private readonly IHighlightService _highlightService;

    public HighlightsController(IHighlightService highlightService)
    {
        _highlightService = highlightService;
    }

    [HttpGet]
    public async Task<ActionResult<List<HighlightDto>>> GetHighlights(
        [FromQuery] string range = "week",
        [FromQuery] string? sport = null)
    {
        try
        {
            var highlights = await _highlightService.GetHighlightsAsync(range, sport);
            return Ok(highlights);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetHighlights: {ex.Message}");
            return Ok(new List<HighlightDto>());
        }
    }
}
