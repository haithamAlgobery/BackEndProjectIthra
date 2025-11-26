using Infrastructure.Data;
using Infrastructure.DtoModels.DtoAnalytics;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        protected MyAppDBContext _db;
        public AnalyticsRepository(MyAppDBContext db) => _db = db;

        public async Task<GeneralStatsDto> GetGeneralStatsAsync(DateTime? from, DateTime? to, CancellationToken ct)
        {
            var f = from ?? DateTime.MinValue;
            var t = to ?? DateTime.MaxValue;

            var users = await _db.Users.Where(c => c.DateCreated >= f && c.DateCreated <= t).CountAsync(ct);
            var contents = await _db.Contents.Where(c => c.DateCreate >= f && c.DateCreate <= t).CountAsync(ct);
            var views = await _db.showings.Where(s => s.ViewedAt >= f && s.ViewedAt <= t).CountAsync(ct);
            var comments = await _db.Comments.Where(cm => cm.DateCreated >= f && cm.DateCreated <= t).CountAsync(ct);
            var downloads = await _db.FilesDownload.Where(fd => fd.DateCreated >= f && fd.DateCreated <= t).CountAsync(ct);

            return new GeneralStatsDto
            {
                Users = users,
                Contents = contents,
                Views = views,
                Comments = comments,
                Downloads = downloads
            };
        }



        public async Task<IList<ContentTopDto>> GetTopContentsAsync(DateTime? from, DateTime? to, int topN, CancellationToken ct)
        {
            var f = from ?? DateTime.MinValue;
            var t = to ?? DateTime.MaxValue;

            var contents = await _db.Contents
                .Where(c => c.DateCreate >= f && c.DateCreate <= t)
                .Select(c => new
                {
                    Content = c,
                    Views = _db.showings.Count(s => s.ContentId == c.Id && s.ViewedAt >= f && s.ViewedAt <= t),
                    Likes = _db.Likes.Count(l => l.ContentId == c.Id && l.DateCreated >= f && l.DateCreated <= t),
                    Comments = _db.Comments.Count(cm => cm.ContentId == c.Id && cm.DateCreated >= f && cm.DateCreated <= t)
                })
                .ToListAsync(ct);

            var ranked = contents
                .Select(x => new
                {
                    x.Content.Id,
                    x.Content.Title,
                    x.Views,
                    x.Likes,
                    x.Comments,
                    Score = (x.Views * 0.6) + (x.Likes * 0.3) + (x.Comments * 0.1)
                })
                .OrderByDescending(x => x.Score)
                .Take(topN)
                .Select(x => new ContentTopDto
                {
                    ContentId = x.Id,
                    Title = x.Title,
                    Views = x.Views,
                    Likes = x.Likes,
                    Comments = x.Comments
                })
                .ToList();

            return ranked;
        }

        public async Task<IList<UserTopDto>> GetTopUsersAsync(DateTime? from, DateTime? to, int topN, CancellationToken ct)
        {
            var f = from ?? DateTime.MinValue;
            var t = to ?? DateTime.MaxValue;

            var users = await _db.Users
                .Select(u => new
                {
                    User = u,
                    Posts = _db.Contents.Count(c => c.UserId == u.Id && c.DateCreate >= f && c.DateCreate <= t),
                    Views = _db.showings.Count(s => s.UserId == u.Id && s.ViewedAt >= f && s.ViewedAt <= t),
                    Likes = _db.Likes.Count(l => l.UserId == u.Id && l.DateCreated >= f && l.DateCreated <= t),
                    Comments = _db.Comments.Count(cm => cm.UserId == u.Id && cm.DateCreated >= f && cm.DateCreated <= t)
                })
                .ToListAsync(ct);

            var ranked = users
                .Select(x => new
                {
                    x.User.Id,
                    x.Posts,
                    x.Views,
                    x.Likes,
                    x.Comments,
                    Score = (x.Views * 0.5) + (x.Likes * 0.3) + (x.Comments * 0.2)
                })
                .OrderByDescending(x => x.Score)
                .Take(topN)
                .Select(x => new UserTopDto
                {
                    UserId = x.Id,
                    Posts = x.Posts,
                    Views = x.Views,
                    Likes = x.Likes,
                    Comments = x.Comments
                })
                .ToList();

            return ranked;
        }




        public async Task<IList<DailyUsageDto>> GetDailyUsageAsync(DateTime? from, DateTime? to, CancellationToken ct)
        {
            var f = from?.Date ?? DateTime.MinValue;
            var t = to?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            // 1. عدد المنشورات في كل يوم
            var postsPerDay = await _db.Contents
                .Where(c => c.DateCreate >= f && c.DateCreate <= t)
                .GroupBy(c => c.DateCreate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Posts = g.Count()
                })
                .ToListAsync(ct);

            // 2. عدد المشاهدات في كل يوم
            var viewsPerDay = await _db.showings
                .Where(v => v.ViewedAt >= f && v.ViewedAt <= t)
                .GroupBy(v => v.ViewedAt.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Views = g.Count()
                })
                .ToListAsync(ct);

            // 3. دمج النتائج
            var result = (from date in postsPerDay.Select(p => p.Date)
                             .Union(viewsPerDay.Select(v => v.Date))
                             .Distinct()
                          orderby date
                          select new DailyUsageDto
                          {
                              Date = date,
                              Posts = postsPerDay.FirstOrDefault(p => p.Date == date)?.Posts ?? 0,
                              Views = viewsPerDay.FirstOrDefault(v => v.Date == date)?.Views ?? 0
                          })
                         .ToList();

            return result;
        }


        public async Task<UserActivityDto> GetUserActivityAsync(string userId, DateTime? from, DateTime? to, CancellationToken ct)
        {
            var f = from ?? DateTime.MinValue;
            var t = to ?? DateTime.MaxValue;

            var posts = await _db.Contents.Where(c => c.UserId == userId && c.DateCreate >= f && c.DateCreate <= t).CountAsync(ct);
            var views = await _db.showings.Where(s => s.UserId == userId && s.ViewedAt >= f && s.ViewedAt <= t).CountAsync(ct);
            var comments = await _db.Comments.Where(cm => cm.UserId == userId && cm.DateCreated >= f && cm.DateCreated <= t).CountAsync(ct);
            var likes = await _db.Likes.Where(l => l.UserId == userId && l.DateCreated >= f && l.DateCreated <= t).CountAsync(ct);
            var downloads = await _db.FilesDownload.Where(fd => fd.UserId == userId && fd.DateCreated >= f && fd.DateCreated <= t).CountAsync(ct);

            return new UserActivityDto
            {
                UserId = userId,
                Posts = posts,
                Views = views,
                Comments = comments,
                Likes = likes,
                Downloads = downloads
            };
        }
   
    
    
    }
}
