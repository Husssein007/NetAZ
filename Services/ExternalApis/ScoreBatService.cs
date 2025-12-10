using System.Text.Json;

namespace ArenaZone.Api.Services.ExternalApis;

public class ScoreBatService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ScoreBatService> _logger;
    private const string ApiUrl = "https://www.scorebat.com/video-api/v3/feed/";

    public ScoreBatService(HttpClient httpClient, ILogger<ScoreBatService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        
        // Ajouter des headers pour éviter le 403
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        _httpClient.DefaultRequestHeaders.Add("Referer", "https://www.scorebat.com/");
    }

    public async Task<List<ScoreBatHighlight>> GetHighlightsAsync()
    {
        try
        {
            _logger.LogInformation("Fetching ScoreBat highlights from {Url}", ApiUrl);
            
            var response = await _httpClient.GetAsync(ApiUrl);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("ScoreBat API returned {StatusCode}. Using fallback static data.", response.StatusCode);
                return GetStaticHighlights();
            }
            
            var content = await response.Content.ReadAsStringAsync();
            
            // ScoreBat retourne directement un array, pas un objet avec "response"
            var highlights = JsonSerializer.Deserialize<List<ScoreBatHighlight>>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
            
            var result = highlights ?? new List<ScoreBatHighlight>();
            _logger.LogInformation("Successfully fetched {Count} ScoreBat highlights", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching ScoreBat highlights, using fallback data");
            return GetStaticHighlights();
        }
    }
    
    private List<ScoreBatHighlight> GetStaticHighlights()
    {
        // Données statiques de highlights comme fallback
        return new List<ScoreBatHighlight>
        {
            new() 
            { 
                Title = "Manchester United vs Liverpool - Highlights", 
                Url = "https://www.scorebat.com/", 
                Thumbnail = "https://via.placeholder.com/640x360?text=Football+Highlight",
                Date = DateTime.UtcNow.AddDays(-1),
                Competition = "Premier League"
            },
            new() 
            { 
                Title = "Real Madrid vs Barcelona - Full Match Highlights", 
                Url = "https://www.scorebat.com/", 
                Thumbnail = "https://via.placeholder.com/640x360?text=Football+Highlight",
                Date = DateTime.UtcNow.AddDays(-2),
                Competition = "La Liga"
            },
            new() 
            { 
                Title = "Bayern Munich vs Borussia Dortmund", 
                Url = "https://www.scorebat.com/", 
                Thumbnail = "https://via.placeholder.com/640x360?text=Football+Highlight",
                Date = DateTime.UtcNow.AddDays(-3),
                Competition = "Bundesliga"
            },
            new() 
            { 
                Title = "PSG vs Marseille - Goals & Highlights", 
                Url = "https://www.scorebat.com/", 
                Thumbnail = "https://via.placeholder.com/640x360?text=Football+Highlight",
                Date = DateTime.UtcNow.AddDays(-4),
                Competition = "Ligue 1"
            },
            new() 
            { 
                Title = "Chelsea vs Arsenal - Extended Highlights", 
                Url = "https://www.scorebat.com/", 
                Thumbnail = "https://via.placeholder.com/640x360?text=Football+Highlight",
                Date = DateTime.UtcNow.AddDays(-5),
                Competition = "Premier League"
            }
        };
    }
}

public class ScoreBatHighlight
{
    public string Title { get; set; } = string.Empty;
    public string Embed { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Thumbnail { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public List<ScoreBatVideo> Videos { get; set; } = new();
    public string Competition { get; set; } = string.Empty;
}

public class ScoreBatVideo
{
    public string Title { get; set; } = string.Empty;
    public string Embed { get; set; } = string.Empty;
}
