using Infrastructure.DtoModels.DtoAnalytics;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.Services.IManagerServices;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IAnalyticsRepository _repo;
        private readonly IMemoryCache _cache;

        public AnalyticsService(IAnalyticsRepository repo, IMemoryCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

        private static string CacheKey(string prefix, params object?[] args)
            => $"{prefix}:{string.Join(":", args.Select(a => a?.ToString() ?? "null"))}";

        public async Task<GeneralStatsDto> GetGeneralStatsAsync(DateTime? from, DateTime? to, CancellationToken ct)
        {
            var key = CacheKey("reports:general", from, to);
            if (_cache.TryGetValue(key, out GeneralStatsDto? cached))
                return cached!;

            var result = await _repo.GetGeneralStatsAsync(from, to, ct);
            _cache.Set(key, result, TimeSpan.FromMinutes(1));
            return result;
        }

        public async Task<IList<ContentTopDto>> GetTopContentsAsync(DateTime? from, DateTime? to, int topN, CancellationToken ct)
        {
            var key = CacheKey("reports:topcontent", from, to, topN);
            if (_cache.TryGetValue(key, out IList<ContentTopDto>? cached))
                return cached!;

            var result = await _repo.GetTopContentsAsync(from, to, topN, ct);
            _cache.Set(key, result, TimeSpan.FromMinutes(2));
            return result;
        }

        public async Task<IList<UserTopDto>> GetTopUsersAsync(DateTime? from, DateTime? to, int topN, CancellationToken ct)
        {
            var key = CacheKey("reports:topusers", from, to, topN);
            if (_cache.TryGetValue(key, out IList<UserTopDto>? cached))
                return cached!;

            var result = await _repo.GetTopUsersAsync(from, to, topN, ct);
            _cache.Set(key, result, TimeSpan.FromMinutes(2));
            return result;
        }

        public async Task<IList<DailyUsageDto>> GetDailyUsageAsync(DateTime? from, DateTime? to, CancellationToken ct)
        {
            var key = CacheKey("reports:dailyusage", from, to);
            if (_cache.TryGetValue(key, out IList<DailyUsageDto>? cached))
                return cached!;

            var result = await _repo.GetDailyUsageAsync(from, to, ct);
            _cache.Set(key, result, TimeSpan.FromMinutes(5));
            return result;
        }

        public async Task<UserActivityDto> GetUserActivityAsync(string userId, DateTime? from, DateTime? to, CancellationToken ct)
        {
            var key = CacheKey("reports:useractivity", userId, from, to);
            if (_cache.TryGetValue(key, out UserActivityDto? cached))
                return cached!;

            var result = await _repo.GetUserActivityAsync(userId, from, to, ct);
            _cache.Set(key, result, TimeSpan.FromMinutes(1));
            return result;
        }
    }

}
