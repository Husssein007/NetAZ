using ArenaZone.Api.Domain;
using ArenaZone.Api.Infrastructure;
using ArenaZone.Api.Services.ExternalApis;
using Microsoft.EntityFrameworkCore;

namespace ArenaZone.Api.Services;

public class DataSyncService
{
    private readonly ArenaZoneDbContext _context;
    private readonly NbaApiService _nbaService;
    private readonly ScoreBatService _scoreBatService;
    private readonly RssNewsService _newsService;
    private readonly ILogger<DataSyncService> _logger;

    public DataSyncService(
        ArenaZoneDbContext context,
        NbaApiService nbaService,
        ScoreBatService scoreBatService,
        RssNewsService newsService,
        ILogger<DataSyncService> logger)
    {
        _context = context;
        _nbaService = nbaService;
        _scoreBatService = scoreBatService;
        _newsService = newsService;
        _logger = logger;
    }

    public async Task SyncNbaTeamsAsync()
    {
        _logger.LogInformation("Starting NBA teams sync");
        
        var nbaTeams = await _nbaService.GetTeamsAsync();
        var league = await GetOrCreateLeagueAsync("NBA", "NBA");

        foreach (var nbaTeam in nbaTeams)
        {
            var existingTeam = await _context.Teams
                .FirstOrDefaultAsync(t => t.ExternalId == nbaTeam.Id.ToString() && t.League.Sport == "NBA");

            if (existingTeam == null)
            {
                var team = new Team
                {
                    Name = nbaTeam.Name,
                    City = nbaTeam.City,
                    ExternalId = nbaTeam.Id.ToString(),
                    LeagueId = league.Id,
                    // Utiliser une URL de logo NBA avec fallback
                    LogoUrl = GenerateTeamLogoUrl(nbaTeam.Id, nbaTeam.Abbreviation, nbaTeam.Name)
                };
                _context.Teams.Add(team);
            }
            else
            {
                // Mettre à jour le logo si nécessaire
                if (string.IsNullOrEmpty(existingTeam.LogoUrl))
                {
                    existingTeam.LogoUrl = GenerateTeamLogoUrl(nbaTeam.Id, nbaTeam.Abbreviation, nbaTeam.Name);
                }
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Synced {nbaTeams.Count} NBA teams");
    }
    
    private string GenerateTeamLogoUrl(int teamId, string abbreviation, string teamName)
    {
        // Utiliser une API de placeholder avec l'abréviation de l'équipe
        return $"https://ui-avatars.com/api/?name={abbreviation}&size=200&background=1e293b&color=8b5cf6&bold=true&font-size=0.5";
    }

    public async Task SyncNbaPlayersAsync()
    {
        _logger.LogInformation("Starting NBA players sync");
        
        var nbaPlayers = await _nbaService.GetPlayersAsync(1, 100);
        
        foreach (var nbaPlayer in nbaPlayers)
        {
            var team = await _context.Teams
                .FirstOrDefaultAsync(t => t.ExternalId == nbaPlayer.Team.Id.ToString());

            if (team == null) continue;

            var existingPlayer = await _context.Players
                .FirstOrDefaultAsync(p => p.ExternalId == nbaPlayer.Id.ToString());

            if (existingPlayer == null)
            {
                var height = $"{nbaPlayer.Height_Feet}'{nbaPlayer.Height_Inches}\"";
                var player = new Player
                {
                    FirstName = nbaPlayer.First_Name,
                    LastName = nbaPlayer.Last_Name,
                    ExternalId = nbaPlayer.Id.ToString(),
                    Position = nbaPlayer.Position,
                    Height = height,
                    Weight = nbaPlayer.Weight_Pounds,
                    TeamId = team.Id,
                    // Générer une URL de photo de joueur (fallback vers placeholder)
                    PhotoUrl = GeneratePlayerPhotoUrl(nbaPlayer.Id, nbaPlayer.First_Name, nbaPlayer.Last_Name)
                };
                _context.Players.Add(player);
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Synced {nbaPlayers.Count} NBA players");
    }
    
    private string GeneratePlayerPhotoUrl(int playerId, string firstName, string lastName)
    {
        // Utiliser une API de placeholder avec initiales
        var initials = $"{firstName.FirstOrDefault()}{lastName.FirstOrDefault()}";
        return $"https://ui-avatars.com/api/?name={firstName}+{lastName}&size=200&background=1e293b&color=8b5cf6&bold=true";
    }

    public async Task SyncNbaGamesAsync()
    {
        _logger.LogInformation("Starting NBA games sync");
        
        var games = await _nbaService.GetGamesAsync(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(7));
        var league = await GetOrCreateLeagueAsync("NBA", "NBA");

        foreach (var game in games)
        {
            var homeTeam = await _context.Teams
                .FirstOrDefaultAsync(t => t.ExternalId == game.Home_Team.Id.ToString());
            var awayTeam = await _context.Teams
                .FirstOrDefaultAsync(t => t.ExternalId == game.Visitor_Team.Id.ToString());

            if (homeTeam == null || awayTeam == null) continue;

            var existingMatch = await _context.Matches
                .FirstOrDefaultAsync(m => m.ExternalId == game.Id.ToString());

            if (existingMatch == null)
            {
                var match = new Match
                {
                    ExternalId = game.Id.ToString(),
                    Date = game.Date,
                    HomeTeamId = homeTeam.Id,
                    AwayTeamId = awayTeam.Id,
                    HomeScore = game.Home_Team_Score > 0 ? game.Home_Team_Score : null,
                    AwayScore = game.Visitor_Team_Score > 0 ? game.Visitor_Team_Score : null,
                    Status = game.Status,
                    LeagueId = league.Id
                };
                _context.Matches.Add(match);
            }
            else
            {
                existingMatch.HomeScore = game.Home_Team_Score > 0 ? game.Home_Team_Score : null;
                existingMatch.AwayScore = game.Visitor_Team_Score > 0 ? game.Visitor_Team_Score : null;
                existingMatch.Status = game.Status;
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Synced {games.Count} NBA games");
    }

    public async Task SyncHighlightsAsync()
    {
        _logger.LogInformation("Starting highlights sync");
        
        var highlights = await _scoreBatService.GetHighlightsAsync();

        foreach (var highlight in highlights.Take(50))
        {
            var existingHighlight = await _context.Highlights
                .FirstOrDefaultAsync(h => h.VideoUrl == highlight.Url);

            if (existingHighlight == null)
            {
                var newHighlight = new Highlight
                {
                    Title = highlight.Title,
                    VideoUrl = highlight.Url,
                    // S'assurer qu'il y a toujours une thumbnail
                    ThumbnailUrl = !string.IsNullOrEmpty(highlight.Thumbnail) 
                        ? highlight.Thumbnail 
                        : "https://via.placeholder.com/640x360/1e293b/8b5cf6?text=Football+Highlight",
                    Date = highlight.Date,
                    Sport = "Football"
                };
                _context.Highlights.Add(newHighlight);
            }
            else
            {
                // Mettre à jour la thumbnail si elle est vide
                if (string.IsNullOrEmpty(existingHighlight.ThumbnailUrl) && !string.IsNullOrEmpty(highlight.Thumbnail))
                {
                    existingHighlight.ThumbnailUrl = highlight.Thumbnail;
                }
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Synced {highlights.Count} highlights");
    }

    public async Task SyncNewsAsync()
    {
        _logger.LogInformation("Starting news sync");
        
        var newsItems = await _newsService.GetNewsAsync();

        foreach (var newsItem in newsItems.Take(100))
        {
            var existingNews = await _context.News
                .FirstOrDefaultAsync(n => n.Url == newsItem.Url);

            if (existingNews == null)
            {
                var news = new News
                {
                    Title = newsItem.Title,
                    Description = newsItem.Description,
                    Url = newsItem.Url,
                    // S'assurer qu'il y a toujours une image
                    ImageUrl = !string.IsNullOrEmpty(newsItem.ImageUrl) 
                        ? newsItem.ImageUrl 
                        : GenerateNewsPlaceholder(newsItem.Source),
                    PublishedAt = newsItem.PublishedDate
                };
                _context.News.Add(news);
            }
            else
            {
                // Mettre à jour l'image si elle est vide
                if (string.IsNullOrEmpty(existingNews.ImageUrl) && !string.IsNullOrEmpty(newsItem.ImageUrl))
                {
                    existingNews.ImageUrl = newsItem.ImageUrl;
                }
            }
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation($"Synced {newsItems.Count} news items");
    }
    
    private string GenerateNewsPlaceholder(string source)
    {
        var color = source switch
        {
            "ESPN_NBA" => "e63946",
            "NBA" => "1d428a",
            "BBC_Football" => "bb1919",
            _ => "8b5cf6"
        };
        return $"https://via.placeholder.com/400x300/{color}/ffffff?text=Sports+News";
    }

    private async Task<League> GetOrCreateLeagueAsync(string name, string sport)
    {
        var league = await _context.Leagues.FirstOrDefaultAsync(l => l.Name == name);
        
        if (league == null)
        {
            league = new League
            {
                Name = name,
                Sport = sport,
                ExternalId = name.ToLower(),
                LogoUrl = string.Empty
            };
            _context.Leagues.Add(league);
            await _context.SaveChangesAsync();
        }

        return league;
    }
}
