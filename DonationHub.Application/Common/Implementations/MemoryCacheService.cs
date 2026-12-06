using DonationHub.Application.Common.Contracts;
using Microsoft.Extensions.Caching.Memory;

namespace DonationHub.Application.Common.Implementations
{
    public class MemoryCacheService(IMemoryCache cache) : ICacheService
    {
        private readonly Dictionary<string, string> _versions = new(StringComparer.Ordinal);
        private readonly object _versionLock = new();

        public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            cache.TryGetValue(key, out T? value);
            return Task.FromResult(value);
        }

        public Task SetAsync<T>(string key, T value, CacheEntryOptions options, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var entryOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = options.AbsoluteExpiration,
                SlidingExpiration = options.SlidingExpiration
            };
            cache.Set(key, value, entryOptions);
            return Task.CompletedTask;
        }

        public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CacheEntryOptions options, CancellationToken cancellationToken = default)
        {
            if (cache.TryGetValue(key, out T? cached))
                return cached!;

            var value = await factory(cancellationToken);
            await SetAsync(key, value, options, cancellationToken);
            return value;
        }

        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            cache.Remove(key);
            return Task.CompletedTask;
        }

        public Task<string> GetVersionAsync(string scope, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lock (_versionLock)
            {
                if (!_versions.TryGetValue(scope, out var version))
                {
                    version = Guid.NewGuid().ToString("N");
                    _versions[scope] = version;
                }
                return Task.FromResult(version);
            }
        }

        public Task InvalidateAsync(string scope, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lock (_versionLock)
                _versions[scope] = Guid.NewGuid().ToString("N");
            return Task.CompletedTask;
        }
    }
}
