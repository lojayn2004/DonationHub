using System.Text;
using System.Text.Json;
using DonationHub.Application.Common.Contracts;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace DonationHub.Infrastructure.Implementations
{
    public class DistributedCacheService(
        IDistributedCache cache,
        ILogger<DistributedCacheService> logger) : ICacheService
    {
        public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                var bytes = await cache.GetAsync(key, cancellationToken);
                return bytes is null
                    ? default
                    : JsonSerializer.Deserialize<T>(Encoding.UTF8.GetString(bytes));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Redis cache read failed for key {CacheKey}; falling back to the database.", key);
                return default;
            }
        }

        public async Task SetAsync<T>(string key, T value, CacheEntryOptions options, CancellationToken cancellationToken = default)
        {
            try
            {
                var bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value));
                await cache.SetAsync(key, bytes, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = options.AbsoluteExpiration,
                    SlidingExpiration = options.SlidingExpiration
                }, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Redis cache write failed for key {CacheKey}.", key);
            }
        }

        public async Task<T> GetOrCreateAsync<T>(string key, 
                                                 Func<CancellationToken, 
                                                 Task<T>> factory,
                                                 CacheEntryOptions options,
                                                 CancellationToken cancellationToken = default)
        {
            var cached = await GetAsync<T>(key, cancellationToken);
            if (cached is not null)
                return cached;

            var value = await factory(cancellationToken);
            await SetAsync(key, value, options, cancellationToken);
            return value;
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            try
            {
                await cache.RemoveAsync(key, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Redis cache removal failed for key {CacheKey}.", key);
            }
        }

        public async Task<string> GetVersionAsync(string scope, CancellationToken cancellationToken = default)
        {
            var key = $"cache:version:{scope}";
            try
            {
                var bytes = await cache.GetAsync(key, cancellationToken);
                if (bytes is not null)
                    return Encoding.UTF8.GetString(bytes);

                var version = Guid.NewGuid().ToString("N");
                await cache.SetAsync(key, Encoding.UTF8.GetBytes(version), new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(365)
                }, cancellationToken);
                return version;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Redis version read failed for scope {CacheScope}; using a process-unique version.", scope);
                return Guid.NewGuid().ToString("N");
            }
        }

        public async Task InvalidateAsync(string scope, CancellationToken cancellationToken = default)
        {
            var key = $"cache:version:{scope}";
            try
            {
                var version = Guid.NewGuid().ToString("N");
                await cache.SetAsync(key, Encoding.UTF8.GetBytes(version), new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(365)
                }, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Redis invalidation failed for scope {CacheScope}.", scope);
            }
        }
    }
}
