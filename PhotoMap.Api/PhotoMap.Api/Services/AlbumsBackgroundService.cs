using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PhotoMap.Api.Domain.Services;
using PhotoMap.Api.Services.Services;

namespace PhotoMap.Api.Services
{
    /// <summary>
    /// Keeps the generated albums up to date: on start, and then whenever the signal tells that photos or videos
    /// were saved, deleted or given a location. Each round generates the albums of every user from the photos and
    /// videos of their camera uploads; albums that come out the same as they were are left as they are.
    /// </summary>
    public class AlbumsBackgroundService : BackgroundService
    {
        private static readonly TimeSpan RetryDelay = TimeSpan.FromMinutes(1);

        /// <summary>
        /// A run of a photo source saves the photos a batch at a time; waiting a little after the first save lets
        /// the next ones come down to the same round, rather than a round for each.
        /// </summary>
        private static readonly TimeSpan SettleDelay = TimeSpan.FromSeconds(10);

        private readonly AlbumsSignal _signal;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<AlbumsBackgroundService> _logger;

        public AlbumsBackgroundService(
            AlbumsSignal signal,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<AlbumsBackgroundService> logger)
        {
            _signal = signal;
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation($"{nameof(AlbumsBackgroundService)} is running.");

            try
            {
                while (true)
                {
                    try
                    {
                        await GenerateAlbumsAsync();
                    }
                    catch (Exception e) when (e is not OperationCanceledException)
                    {
                        // an exception would stop the application; the albums are generated again later instead
                        _logger.LogError(e, "Failed to generate the albums, trying again in {RetryDelay}", RetryDelay);

                        await Task.Delay(RetryDelay, stoppingToken);
                        continue;
                    }

                    await _signal.WaitAsync(stoppingToken);
                    await Task.Delay(SettleDelay, stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                // Prevent throwing if stoppingToken was signaled
            }
        }

        private async Task GenerateAlbumsAsync()
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var albumService = scope.ServiceProvider.GetRequiredService<IAlbumService>();

            var count = await albumService.GenerateAllAsync();
            if (count > 0)
            {
                _logger.LogInformation("Generated {AlbumCount} albums", count);
            }
        }
    }
}
