using Domain.Models;
using Infrastructure.CacheService.view;
using Infrastructure.DtoModels.DtoView;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Services.IManagerServices;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class ViewService :IViewService
    {
        private readonly IUnitOfWork _unitOf;
      
        private readonly IViewCacheService _cache;
        private readonly ILogger<ViewService> _logger;

        public ViewService(IUnitOfWork unitOf, 
                           IViewCacheService cache,
                           ILogger<ViewService> logger)
        {
            _unitOf = unitOf;
         
            _cache = cache;
            _logger = logger;
        }

        public async Task<RegisterViewsResult> RegisterViewsAsync(List<string> contentIdStrings, string? userId, string? ip)
        {
            var result = new RegisterViewsResult { Requested = contentIdStrings?.Count ?? 0 };
            if (contentIdStrings == null || contentIdStrings.Count == 0) return result;

            // 1) تحويل string -> Guid
            var guids = new List<Guid>();
            foreach (var s in contentIdStrings)
            {
                if (Guid.TryParse(s, out var g)) guids.Add(g);
                else result.InvalidIds++;
            }

            if (!guids.Any()) return result;

            // 2) جلب ال IDs الموجودة باستعلام واحد
            var existing = await _unitOf.Content.GetExistingContentIdsAsync(guids);
            var existingSet = existing.ToHashSet();
            result.NotFoundContent = guids.Count - existingSet.Count;
            if (!existingSet.Any()) return result;

            // 3) فلترة عبر الكاش
            var userKey = string.IsNullOrEmpty(userId) ? $"anon:{ip}" : $"user:{userId}";
            var now = DateTime.UtcNow;
            var toInsert = new List<Showing>();

            foreach (var id in existingSet)
            {
                if (_cache.TryMarkRecentlyViewed(userKey, id))
                {
                    result.DuplicatesSkippedByCache++;
                    continue;
                }

                toInsert.Add(new Showing
                {
                    ContentId = id,
                    UserId = userId,
                    IPAddress = ip,
                    ViewedAt = now
                });
            }

            // 4) إدخال دفعة
            if (toInsert.Any())
            {
                await _unitOf.View.BulkInsertAsync(toInsert);
                result.Inserted = toInsert.Count;
            }

            return result;
        }

        public async Task<bool> RegisterSingleViewAsync(string contentIdString, string? userId, string? ip)
        {
            if (!Guid.TryParse(contentIdString, out var contentId)) return false;

            var exists = await _unitOf.Content.ExistsAsync(contentId);
            if (!exists) return false;

            var userKey = string.IsNullOrEmpty(userId) ? $"anon:{ip}" : $"user:{userId}";

            if (_cache.TryMarkRecentlyViewed(userKey, contentId)) return false;

            var showing = new Showing
            {
                ContentId = contentId,
                UserId = userId,
                IPAddress = ip,
                ViewedAt = DateTime.UtcNow
            };

            await _unitOf.View.BulkInsertAsync(new[] { showing });
            return true;
        }
    }
}
