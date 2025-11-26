using Infrastructure.CacheService;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.Helpers;
using Infrastructure.SettingsClass;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.ContentBrowserCache
{
    
   

    public class ContentBrowserCache : IContentBrowserCache
    {
        private readonly IDistributedCache _distributedCache; // أو IMemoryCache إذا محلي
        private readonly AppSettings _settings;
        public ContentBrowserCache(IDistributedCache distributedCache, IOptions<AppSettings> options)
        {
            _distributedCache = distributedCache;
            _settings = options.Value;
        }

        public async Task<IEnumerable<CachedContentDto>?> GetAsync(DtoModelBrowsing model)
        {
            if (!string.IsNullOrEmpty(model.UserName) || !string.IsNullOrEmpty(model.SearchKey))
                return null;

            if (model.Skip >= _settings.Cache.ContentBrowserCountPage)
                return null;

            var key = CacheKeyBuilder.Build(model);
            var bytes = await _distributedCache.GetAsync(key);
            if (bytes == null) return null;
            // deserialize (use System.Text.Json)
            return JsonSerializer.Deserialize<IEnumerable<CachedContentDto>>(bytes);
        }

        public async Task SetAsync(DtoModelBrowsing model, IEnumerable<CachedContentDto> data)
        {
            if (!string.IsNullOrEmpty(model.UserName) || !string.IsNullOrEmpty(model.SearchKey)) return;
            if (model.Skip >= _settings.Cache.ContentBrowserCountPage) return;

            var key = CacheKeyBuilder.Build(model);
            var bytes = JsonSerializer.SerializeToUtf8Bytes(data);
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_settings.Cache.ContentBrowserCacheMn)
            };
            await _distributedCache.SetAsync(key, bytes, options);
        }

        public async Task RemoveByKey(string key) => await _distributedCache.RemoveAsync(key);

       
    }



}
