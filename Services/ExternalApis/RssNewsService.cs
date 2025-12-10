using System.ServiceModel.Syndication;
using System.Xml;

namespace ArenaZone.Api.Services.ExternalApis;

public class RssNewsService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RssNewsService> _logger;

    private readonly Dictionary<string, string> _rssFeeds = new()
    {
        { "ESPN_NBA", "https://www.espn.com/espn/rss/nba/news" },
        { "NBA", "https://www.nba.com/news/rss.xml" },
        { "BBC_Football", "https://feeds.bbci.co.uk/sport/football/rss.xml" }
    };

    public RssNewsService(HttpClient httpClient, ILogger<RssNewsService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<RssNewsItem>> GetNewsAsync(string? feedKey = null)
    {
        var allNews = new List<RssNewsItem>();

        var feedsToFetch = string.IsNullOrEmpty(feedKey) 
            ? _rssFeeds 
            : _rssFeeds.Where(f => f.Key == feedKey).ToDictionary(k => k.Key, v => v.Value);

        foreach (var feed in feedsToFetch)
        {
            try
            {
                var news = await FetchFeedAsync(feed.Key, feed.Value);
                allNews.AddRange(news);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching RSS feed: {FeedKey}", feed.Key);
            }
        }

        // Si aucune news n'a été récupérée, utiliser des données statiques
        if (allNews.Count == 0)
        {
            _logger.LogWarning("No news fetched from RSS feeds, using fallback static data");
            allNews = GetStaticNews();
        }

        return allNews.OrderByDescending(n => n.PublishedDate).ToList();
    }
    
    private List<RssNewsItem> GetStaticNews()
    {
        return new List<RssNewsItem>
        {
            new() 
            { 
                Title = "NBA Season Preview: Top Teams to Watch", 
                Description = "As the new NBA season approaches, here are the top contenders for the championship...",
                Url = "https://www.nba.com/news",
                PublishedDate = DateTime.UtcNow.AddHours(-2),
                Source = "NBA",
                ImageUrl = "https://via.placeholder.com/400x300?text=NBA+News"
            },
            new() 
            { 
                Title = "Premier League: Weekend Recap and Highlights", 
                Description = "A thrilling weekend of Premier League action saw several upsets and amazing goals...",
                Url = "https://www.bbc.com/sport/football",
                PublishedDate = DateTime.UtcNow.AddHours(-5),
                Source = "BBC_Football",
                ImageUrl = "https://via.placeholder.com/400x300?text=Football+News"
            },
            new() 
            { 
                Title = "LeBron James Reaches New Milestone", 
                Description = "Lakers star LeBron James continues to make history with another impressive performance...",
                Url = "https://www.espn.com/nba",
                PublishedDate = DateTime.UtcNow.AddHours(-8),
                Source = "ESPN_NBA",
                ImageUrl = "https://via.placeholder.com/400x300?text=NBA+News"
            },
            new() 
            { 
                Title = "Transfer News: Big Moves Expected This Window", 
                Description = "Several top clubs are preparing major signings as the transfer window heats up...",
                Url = "https://www.bbc.com/sport/football",
                PublishedDate = DateTime.UtcNow.AddHours(-12),
                Source = "BBC_Football",
                ImageUrl = "https://via.placeholder.com/400x300?text=Football+News"
            },
            new() 
            { 
                Title = "NBA All-Star Voting Opens", 
                Description = "Fans can now vote for their favorite players to represent their conferences...",
                Url = "https://www.nba.com/news",
                PublishedDate = DateTime.UtcNow.AddDays(-1),
                Source = "NBA",
                ImageUrl = "https://via.placeholder.com/400x300?text=NBA+News"
            }
        };
    }

    private async Task<List<RssNewsItem>> FetchFeedAsync(string source, string url)
    {
        try
        {
            _logger.LogInformation("Fetching RSS feed: {Source} from {Url}", source, url);
            
            var response = await _httpClient.GetStringAsync(url);
            
            // Configuration XmlReader pour éviter les erreurs DTD et autres problèmes
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Ignore, // Ignorer les DTD
                MaxCharactersFromEntities = 1024,
                XmlResolver = null, // Désactiver la résolution externe
                Async = true
            };
            
            using var stringReader = new StringReader(response);
            using var xmlReader = XmlReader.Create(stringReader, settings);
            
            var feed = SyndicationFeed.Load(xmlReader);
            
            var newsItems = new List<RssNewsItem>();
            
            foreach (var item in feed.Items)
            {
                try
                {
                    // Parser chaque item individuellement pour éviter qu'une erreur bloque tout
                    var newsItem = new RssNewsItem
                    {
                        Title = item.Title?.Text ?? string.Empty,
                        Description = CleanDescription(item.Summary?.Text ?? string.Empty),
                        Url = item.Links.FirstOrDefault()?.Uri.ToString() ?? string.Empty,
                        PublishedDate = ParsePublishDate(item),
                        Source = source,
                        ImageUrl = ExtractImageUrl(item)
                    };
                    
                    // Valider que l'item a au moins un titre et une URL
                    if (!string.IsNullOrEmpty(newsItem.Title) && !string.IsNullOrEmpty(newsItem.Url))
                    {
                        newsItems.Add(newsItem);
                    }
                }
                catch (Exception itemEx)
                {
                    _logger.LogWarning(itemEx, "Error parsing individual RSS item from {Source}, skipping", source);
                    continue; // Ignorer cet item et continuer avec les autres
                }
            }
            
            _logger.LogInformation("Successfully fetched {Count} news items from {Source}", newsItems.Count, source);
            return newsItems;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing RSS feed: {Source}", source);
            return new List<RssNewsItem>();
        }
    }
    
    private DateTime ParsePublishDate(SyndicationItem item)
    {
        try
        {
            // Essayer d'abord PublishDate
            if (item.PublishDate != DateTimeOffset.MinValue)
            {
                return item.PublishDate.DateTime;
            }
            
            // Essayer LastUpdatedTime
            if (item.LastUpdatedTime != DateTimeOffset.MinValue)
            {
                return item.LastUpdatedTime.DateTime;
            }
            
            // Par défaut, utiliser la date actuelle
            return DateTime.UtcNow;
        }
        catch
        {
            // En cas d'erreur de parsing de date, utiliser la date actuelle
            return DateTime.UtcNow;
        }
    }
    
    private string CleanDescription(string description)
    {
        if (string.IsNullOrEmpty(description))
            return string.Empty;
            
        // Nettoyer les balises HTML basiques
        description = System.Text.RegularExpressions.Regex.Replace(description, "<.*?>", string.Empty);
        
        // Limiter la longueur
        if (description.Length > 500)
        {
            description = description.Substring(0, 497) + "...";
        }
        
        return description.Trim();
    }

    private string ExtractImageUrl(SyndicationItem item)
    {
        try
        {
            var mediaContent = item.ElementExtensions
                .FirstOrDefault(e => e.OuterName == "thumbnail" || e.OuterName == "content");
            
            if (mediaContent != null)
            {
                var element = mediaContent.GetObject<XmlElement>();
                return element.GetAttribute("url") ?? string.Empty;
            }
        }
        catch { }
        
        return string.Empty;
    }
}

public class RssNewsItem
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public string Source { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
