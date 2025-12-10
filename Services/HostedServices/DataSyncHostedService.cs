namespace ArenaZone.Api.Services.HostedServices;

public class DataSyncHostedService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DataSyncHostedService> _logger;
    private readonly TimeSpan _syncInterval = TimeSpan.FromHours(2);

    public DataSyncHostedService(IServiceProvider serviceProvider, ILogger<DataSyncHostedService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Data Sync Hosted Service started");

        // Initial sync on startup
        await PerformSyncAsync();

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(_syncInterval, stoppingToken);
            await PerformSyncAsync();
        }
    }

    private async Task PerformSyncAsync()
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var syncService = scope.ServiceProvider.GetRequiredService<DataSyncService>();

            _logger.LogInformation("Starting data synchronization");

            await syncService.SyncNbaTeamsAsync();
            await syncService.SyncNbaPlayersAsync();
            await syncService.SyncNbaGamesAsync();
            await syncService.SyncHighlightsAsync();
            await syncService.SyncNewsAsync();

            _logger.LogInformation("Data synchronization completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during data synchronization");
        }
    }
}
