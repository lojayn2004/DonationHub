namespace DonationHub.Application.Common.Contracts
{
    public record CacheEntryOptions(TimeSpan AbsoluteExpiration, TimeSpan SlidingExpiration);

    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
        Task SetAsync<T>(string key, T value,
            CacheEntryOptions options, 
            CancellationToken cancellationToken = default);
        Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, CacheEntryOptions options, CancellationToken cancellationToken = default);
        Task RemoveAsync(string key, CancellationToken cancellationToken = default);
        Task<string> GetVersionAsync(string scope, CancellationToken cancellationToken = default);
        Task InvalidateAsync(string scope, CancellationToken cancellationToken = default);
    }
}
