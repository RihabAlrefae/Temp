using Microsoft.Extensions.Caching.Memory;

namespace EmployeeCoPilot.BusinessLogic.Cache
{
    public class CacheService
    {
        private readonly IMemoryCache _cache;

        public CacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        // Method to get a cached value
        public T GetCachedValue<T>(string key)
        {
            if (_cache.TryGetValue(key, out T value))
            {
                return value;
            }
            return default; // Return default if not found
        }

        // Method to set a cached value
        public void SetCachedValue<T>(string key, T value, TimeSpan expirationTime)
        {
            var cacheEntryOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expirationTime
            };

            _cache.Set(key, value, cacheEntryOptions);
        }
    }
}
