namespace ArenaZone.Api.DTOs;

public class UpdateImageDto
{
    public string ImageUrl { get; set; } = string.Empty;
}

public class UpdatePlayerImageDto
{
    public int PlayerId { get; set; }
    public string PhotoUrl { get; set; } = string.Empty;
}

public class UpdateTeamImageDto
{
    public int TeamId { get; set; }
    public string LogoUrl { get; set; } = string.Empty;
}

public class UpdateHighlightImageDto
{
    public int HighlightId { get; set; }
    public string ThumbnailUrl { get; set; } = string.Empty;
}

public class UpdateNewsImageDto
{
    public int NewsId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
