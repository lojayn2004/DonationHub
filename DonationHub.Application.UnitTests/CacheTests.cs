using DonationHub.Application.Common.Helpers;
using DonationHub.Application.Common.Implementations;
using Microsoft.Extensions.Caching.Memory;

namespace DonationHub.Application.UnitTests
{
    public class CacheTests
    {
        [Fact]
        public void CacheKeys_SeparateLanguagesAndQueryVariants()
        {
            var en = CacheKeys.CampaignList("en", false, 1, 20, null, "active", null, null, true, "v1");
            var ar = CacheKeys.CampaignList("ar", false, 1, 20, null, "active", null, null, true, "v1");
            var admin = CacheKeys.CampaignList("en", true, 1, 20, null, "active", null, null, true, "v1");

            Assert.NotEqual(en, ar);
            Assert.NotEqual(en, admin);
            Assert.Contains("page=1", en);
            Assert.Contains("status=active", en);
        }

        
        //[Fact]
        //public async Task MemoryCache_GetOrCreate_CachesFactoryValue()
        //{
        //    using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        //    var cache = new MemoryCacheService(memoryCache);
        //    var calls = 0;

        //    var first = await cache.GetOrCreateAsync("test:key", _ =>
        //    {
        //        calls++;
        //        return Task.FromResult(42);
        //    }, new CacheEntryOptions(TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(1)));

        //    var second = await cache.GetOrCreateAsync("test:key", _ =>
        //    {
        //        calls++;
        //        return Task.FromResult(99);
        //    }, new CacheEntryOptions(TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(1)));

        //    Assert.Equal(42, first);
        //    Assert.Equal(42, second);
        //    Assert.Equal(1, calls);
        //}

        //[Fact]
        //public async Task MemoryCache_InvalidationChangesVersion()
        //{
        //    using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        //    var cache = new MemoryCacheService(memoryCache);

        //    var first = await cache.GetVersionAsync(CacheScopes.Campaigns);
        //    await cache.InvalidateAsync(CacheScopes.Campaigns);
        //    var second = await cache.GetVersionAsync(CacheScopes.Campaigns);

        //    Assert.NotEqual(first, second);
        //}
    }
}
