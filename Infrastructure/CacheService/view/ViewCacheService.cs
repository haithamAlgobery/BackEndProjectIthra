using Infrastructure.SettingsClass;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.CacheService.view
{
    public class ViewCacheService :IViewCacheService
    {
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _ttl;
        private readonly AppSettings _settings;
        public ViewCacheService(IMemoryCache cache, IOptions<AppSettings> options)
        {
            _cache = cache;
            _settings = options.Value;
            var minutes = _settings.Cache.CacheViewByH;
            _ttl = TimeSpan.FromMinutes(minutes);
        }

        public bool TryMarkRecentlyViewed(string userKey, Guid contentId)
        {
            var key = $"{userKey}:{contentId}";
            if (_cache.TryGetValue(key, out _)) return true;

            _cache.Set(key, true, _ttl);
            return false;
        }
    }
}
