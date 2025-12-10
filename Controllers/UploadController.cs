using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArenaZone.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<UploadController> _logger;
    private const long MaxFileSize = 5 * 1024 * 1024; // 5MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
    private static readonly string[] AllowedMimeTypes = { "image/jpeg", "image/png" };

    public UploadController(IWebHostEnvironment environment, ILogger<UploadController> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    /// <summary>
    /// Upload an image file
    /// </summary>
    /// <param name="file">Image file (JPG/PNG, max 5MB)</param>
    /// <param name="entityType">Entity type: player, team, highlight, news</param>
    /// <returns>URL of uploaded image</returns>
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> UploadImage(IFormFile file, [FromForm] string entityType)
    {
        try
        {
            // Validate file
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No file uploaded" });
            }

            // Validate file size
            if (file.Length > MaxFileSize)
            {
                return BadRequest(new { error = $"File size exceeds maximum limit of {MaxFileSize / 1024 / 1024}MB" });
            }

            // Validate file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return BadRequest(new { error = "Only JPG and PNG files are allowed" });
            }

            // Validate MIME type
            if (!AllowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                return BadRequest(new { error = "Invalid file type" });
            }

            // Validate entity type
            var validEntityTypes = new[] { "player", "team", "highlight", "news" };
            if (string.IsNullOrEmpty(entityType) || !validEntityTypes.Contains(entityType.ToLowerInvariant()))
            {
                return BadRequest(new { error = "Invalid entity type. Must be: player, team, highlight, or news" });
            }

            // Create uploads directory if it doesn't exist
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", entityType.ToLowerInvariant());
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            // Generate unique filename
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsPath, uniqueFileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Generate URL
            var imageUrl = $"{Request.Scheme}://{Request.Host}/uploads/{entityType.ToLowerInvariant()}/{uniqueFileName}";

            _logger.LogInformation("Image uploaded successfully: {ImageUrl}", imageUrl);

            return Ok(new
            {
                url = imageUrl,
                fileName = uniqueFileName,
                size = file.Length,
                contentType = file.ContentType
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image");
            return StatusCode(500, new { error = "An error occurred while uploading the image" });
        }
    }

    /// <summary>
    /// Delete an uploaded image
    /// </summary>
    /// <param name="entityType">Entity type: player, team, highlight, news</param>
    /// <param name="fileName">File name to delete</param>
    [HttpDelete("{entityType}/{fileName}")]
    [Authorize]
    public IActionResult DeleteImage(string entityType, string fileName)
    {
        try
        {
            // Validate entity type
            var validEntityTypes = new[] { "player", "team", "highlight", "news" };
            if (!validEntityTypes.Contains(entityType.ToLowerInvariant()))
            {
                return BadRequest(new { error = "Invalid entity type" });
            }

            // Validate filename (prevent directory traversal)
            if (fileName.Contains("..") || fileName.Contains("/") || fileName.Contains("\\"))
            {
                return BadRequest(new { error = "Invalid file name" });
            }

            var filePath = Path.Combine(_environment.WebRootPath, "uploads", entityType.ToLowerInvariant(), fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(new { error = "File not found" });
            }

            System.IO.File.Delete(filePath);

            _logger.LogInformation("Image deleted successfully: {FileName}", fileName);

            return Ok(new { message = "Image deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image");
            return StatusCode(500, new { error = "An error occurred while deleting the image" });
        }
    }

    /// <summary>
    /// Get upload statistics
    /// </summary>
    [HttpGet("stats")]
    [Authorize]
    public IActionResult GetUploadStats()
    {
        try
        {
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            
            if (!Directory.Exists(uploadsPath))
            {
                return Ok(new
                {
                    totalFiles = 0,
                    totalSize = 0,
                    byEntityType = new Dictionary<string, object>()
                });
            }

            var stats = new Dictionary<string, object>();
            var entityTypes = new[] { "player", "team", "highlight", "news" };
            long totalSize = 0;
            int totalFiles = 0;

            foreach (var entityType in entityTypes)
            {
                var entityPath = Path.Combine(uploadsPath, entityType);
                if (Directory.Exists(entityPath))
                {
                    var files = Directory.GetFiles(entityPath);
                    var size = files.Sum(f => new FileInfo(f).Length);
                    
                    stats[entityType] = new
                    {
                        count = files.Length,
                        size = size,
                        sizeFormatted = FormatBytes(size)
                    };

                    totalFiles += files.Length;
                    totalSize += size;
                }
                else
                {
                    stats[entityType] = new { count = 0, size = 0, sizeFormatted = "0 B" };
                }
            }

            return Ok(new
            {
                totalFiles,
                totalSize,
                totalSizeFormatted = FormatBytes(totalSize),
                byEntityType = stats
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting upload stats");
            return StatusCode(500, new { error = "An error occurred while getting upload statistics" });
        }
    }

    private static string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
