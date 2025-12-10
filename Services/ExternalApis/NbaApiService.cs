using System.Text.Json;
using ArenaZone.Api.Domain;

namespace ArenaZone.Api.Services.ExternalApis;

public class NbaApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NbaApiService> _logger;
    // API v1 est deprecated, utiliser des données statiques ou une alternative
    private const string BaseUrl = "https://api.balldontlie.io/v1";

    public NbaApiService(HttpClient httpClient, ILogger<NbaApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        // Ajouter un User-Agent pour éviter les blocages
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "ArenaZone/1.0");
    }

    public async Task<List<NbaTeamDto>> GetTeamsAsync()
    {
        try
        {
            _logger.LogInformation("Fetching NBA teams from {Url}", $"{BaseUrl}/teams");
            var response = await _httpClient.GetAsync($"{BaseUrl}/teams");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("NBA API returned {StatusCode}. Using fallback static data.", response.StatusCode);
                return GetStaticNbaTeams();
            }
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<NbaTeamsResponse>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
            
            var teams = result?.Data ?? new List<NbaTeamDto>();
            _logger.LogInformation("Successfully fetched {Count} NBA teams", teams.Count);
            return teams;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching NBA teams, using fallback data");
            return GetStaticNbaTeams();
        }
    }
    
    private List<NbaTeamDto> GetStaticNbaTeams()
    {
        // Données statiques des 30 équipes NBA
        return new List<NbaTeamDto>
        {
            new() { Id = 1, Name = "Hawks", City = "Atlanta", Abbreviation = "ATL", Conference = "East", Division = "Southeast" },
            new() { Id = 2, Name = "Celtics", City = "Boston", Abbreviation = "BOS", Conference = "East", Division = "Atlantic" },
            new() { Id = 3, Name = "Nets", City = "Brooklyn", Abbreviation = "BKN", Conference = "East", Division = "Atlantic" },
            new() { Id = 4, Name = "Hornets", City = "Charlotte", Abbreviation = "CHA", Conference = "East", Division = "Southeast" },
            new() { Id = 5, Name = "Bulls", City = "Chicago", Abbreviation = "CHI", Conference = "East", Division = "Central" },
            new() { Id = 6, Name = "Cavaliers", City = "Cleveland", Abbreviation = "CLE", Conference = "East", Division = "Central" },
            new() { Id = 7, Name = "Mavericks", City = "Dallas", Abbreviation = "DAL", Conference = "West", Division = "Southwest" },
            new() { Id = 8, Name = "Nuggets", City = "Denver", Abbreviation = "DEN", Conference = "West", Division = "Northwest" },
            new() { Id = 9, Name = "Pistons", City = "Detroit", Abbreviation = "DET", Conference = "East", Division = "Central" },
            new() { Id = 10, Name = "Warriors", City = "Golden State", Abbreviation = "GSW", Conference = "West", Division = "Pacific" },
            new() { Id = 11, Name = "Rockets", City = "Houston", Abbreviation = "HOU", Conference = "West", Division = "Southwest" },
            new() { Id = 12, Name = "Pacers", City = "Indiana", Abbreviation = "IND", Conference = "East", Division = "Central" },
            new() { Id = 13, Name = "Clippers", City = "LA", Abbreviation = "LAC", Conference = "West", Division = "Pacific" },
            new() { Id = 14, Name = "Lakers", City = "Los Angeles", Abbreviation = "LAL", Conference = "West", Division = "Pacific" },
            new() { Id = 15, Name = "Grizzlies", City = "Memphis", Abbreviation = "MEM", Conference = "West", Division = "Southwest" },
            new() { Id = 16, Name = "Heat", City = "Miami", Abbreviation = "MIA", Conference = "East", Division = "Southeast" },
            new() { Id = 17, Name = "Bucks", City = "Milwaukee", Abbreviation = "MIL", Conference = "East", Division = "Central" },
            new() { Id = 18, Name = "Timberwolves", City = "Minnesota", Abbreviation = "MIN", Conference = "West", Division = "Northwest" },
            new() { Id = 19, Name = "Pelicans", City = "New Orleans", Abbreviation = "NOP", Conference = "West", Division = "Southwest" },
            new() { Id = 20, Name = "Knicks", City = "New York", Abbreviation = "NYK", Conference = "East", Division = "Atlantic" },
            new() { Id = 21, Name = "Thunder", City = "Oklahoma City", Abbreviation = "OKC", Conference = "West", Division = "Northwest" },
            new() { Id = 22, Name = "Magic", City = "Orlando", Abbreviation = "ORL", Conference = "East", Division = "Southeast" },
            new() { Id = 23, Name = "76ers", City = "Philadelphia", Abbreviation = "PHI", Conference = "East", Division = "Atlantic" },
            new() { Id = 24, Name = "Suns", City = "Phoenix", Abbreviation = "PHX", Conference = "West", Division = "Pacific" },
            new() { Id = 25, Name = "Trail Blazers", City = "Portland", Abbreviation = "POR", Conference = "West", Division = "Northwest" },
            new() { Id = 26, Name = "Kings", City = "Sacramento", Abbreviation = "SAC", Conference = "West", Division = "Pacific" },
            new() { Id = 27, Name = "Spurs", City = "San Antonio", Abbreviation = "SAS", Conference = "West", Division = "Southwest" },
            new() { Id = 28, Name = "Raptors", City = "Toronto", Abbreviation = "TOR", Conference = "East", Division = "Atlantic" },
            new() { Id = 29, Name = "Jazz", City = "Utah", Abbreviation = "UTA", Conference = "West", Division = "Northwest" },
            new() { Id = 30, Name = "Wizards", City = "Washington", Abbreviation = "WAS", Conference = "East", Division = "Southeast" }
        };
    }

    public async Task<List<NbaPlayerDto>> GetPlayersAsync(int page = 1, int perPage = 100)
    {
        try
        {
            _logger.LogInformation("Fetching NBA players page {Page}", page);
            var response = await _httpClient.GetAsync($"{BaseUrl}/players?page={page}&per_page={perPage}");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("NBA API returned {StatusCode}. Using fallback static data.", response.StatusCode);
                return GetStaticNbaPlayers();
            }
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<NbaPlayersResponse>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
            
            var players = result?.Data ?? new List<NbaPlayerDto>();
            _logger.LogInformation("Successfully fetched {Count} NBA players", players.Count);
            return players;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching NBA players, using fallback data");
            return GetStaticNbaPlayers();
        }
    }
    
    private List<NbaPlayerDto> GetStaticNbaPlayers()
    {
        // Quelques joueurs NBA populaires comme fallback
        return new List<NbaPlayerDto>
        {
            new() { Id = 1, First_Name = "LeBron", Last_Name = "James", Position = "F", Height_Feet = "6", Height_Inches = "9", Weight_Pounds = "250", Team = new NbaTeamDto { Id = 14, Name = "Lakers", City = "Los Angeles" } },
            new() { Id = 2, First_Name = "Stephen", Last_Name = "Curry", Position = "G", Height_Feet = "6", Height_Inches = "2", Weight_Pounds = "185", Team = new NbaTeamDto { Id = 10, Name = "Warriors", City = "Golden State" } },
            new() { Id = 3, First_Name = "Kevin", Last_Name = "Durant", Position = "F", Height_Feet = "6", Height_Inches = "10", Weight_Pounds = "240", Team = new NbaTeamDto { Id = 24, Name = "Suns", City = "Phoenix" } },
            new() { Id = 4, First_Name = "Giannis", Last_Name = "Antetokounmpo", Position = "F", Height_Feet = "6", Height_Inches = "11", Weight_Pounds = "242", Team = new NbaTeamDto { Id = 17, Name = "Bucks", City = "Milwaukee" } },
            new() { Id = 5, First_Name = "Luka", Last_Name = "Doncic", Position = "G", Height_Feet = "6", Height_Inches = "7", Weight_Pounds = "230", Team = new NbaTeamDto { Id = 7, Name = "Mavericks", City = "Dallas" } },
            new() { Id = 6, First_Name = "Nikola", Last_Name = "Jokic", Position = "C", Height_Feet = "6", Height_Inches = "11", Weight_Pounds = "284", Team = new NbaTeamDto { Id = 8, Name = "Nuggets", City = "Denver" } },
            new() { Id = 7, First_Name = "Joel", Last_Name = "Embiid", Position = "C", Height_Feet = "7", Height_Inches = "0", Weight_Pounds = "280", Team = new NbaTeamDto { Id = 23, Name = "76ers", City = "Philadelphia" } },
            new() { Id = 8, First_Name = "Jayson", Last_Name = "Tatum", Position = "F", Height_Feet = "6", Height_Inches = "8", Weight_Pounds = "210", Team = new NbaTeamDto { Id = 2, Name = "Celtics", City = "Boston" } },
            new() { Id = 9, First_Name = "Damian", Last_Name = "Lillard", Position = "G", Height_Feet = "6", Height_Inches = "2", Weight_Pounds = "195", Team = new NbaTeamDto { Id = 17, Name = "Bucks", City = "Milwaukee" } },
            new() { Id = 10, First_Name = "Anthony", Last_Name = "Davis", Position = "F-C", Height_Feet = "6", Height_Inches = "10", Weight_Pounds = "253", Team = new NbaTeamDto { Id = 14, Name = "Lakers", City = "Los Angeles" } }
        };
    }

    public async Task<List<NbaGameDto>> GetGamesAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            var start = startDate?.ToString("yyyy-MM-dd") ?? DateTime.UtcNow.AddDays(-7).ToString("yyyy-MM-dd");
            var end = endDate?.ToString("yyyy-MM-dd") ?? DateTime.UtcNow.ToString("yyyy-MM-dd");
            
            _logger.LogInformation("Fetching NBA games from {Start} to {End}", start, end);
            var response = await _httpClient.GetAsync($"{BaseUrl}/games?start_date={start}&end_date={end}");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("NBA API returned {StatusCode}. Returning empty games list.", response.StatusCode);
                return new List<NbaGameDto>();
            }
            
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<NbaGamesResponse>(content, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
            
            var games = result?.Data ?? new List<NbaGameDto>();
            _logger.LogInformation("Successfully fetched {Count} NBA games", games.Count);
            return games;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching NBA games");
            return new List<NbaGameDto>();
        }
    }
}

public class NbaTeamsResponse
{
    public List<NbaTeamDto> Data { get; set; } = new();
}

public class NbaTeamDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public string Conference { get; set; } = string.Empty;
    public string Division { get; set; } = string.Empty;
}

public class NbaPlayersResponse
{
    public List<NbaPlayerDto> Data { get; set; } = new();
}

public class NbaPlayerDto
{
    public int Id { get; set; }
    public string First_Name { get; set; } = string.Empty;
    public string Last_Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Height_Feet { get; set; }
    public string? Height_Inches { get; set; }
    public string? Weight_Pounds { get; set; }
    public NbaTeamDto Team { get; set; } = new();
}

public class NbaGamesResponse
{
    public List<NbaGameDto> Data { get; set; } = new();
}

public class NbaGameDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int Home_Team_Score { get; set; }
    public int Visitor_Team_Score { get; set; }
    public string Status { get; set; } = string.Empty;
    public NbaTeamDto Home_Team { get; set; } = new();
    public NbaTeamDto Visitor_Team { get; set; } = new();
}
