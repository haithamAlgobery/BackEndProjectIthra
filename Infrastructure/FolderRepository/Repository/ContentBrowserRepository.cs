using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.Helpers;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class ContentBrowserRepository : IContentBrowserRepository
    {
        private readonly MyAppDBContext _myAppDB;
        private readonly UserManager<ModelUser> _userManager;

        public ContentBrowserRepository(MyAppDBContext myAppDB, UserManager<ModelUser> userManager)
        {
            _myAppDB = myAppDB;
            _userManager = userManager;
        }
        public async Task<Content?> GetByIdAsync(Guid contentId)
        {
            return await _myAppDB.Contents.FindAsync(contentId);
        }
        public async Task<DtoGetFullContent> GetFullContentByIdDtoAsync(Guid contentId, string currentUserId)
        {
            // للتأكد من أن currentUserId لا يسبب NullReference
            var userId = string.IsNullOrWhiteSpace(currentUserId) ? null : currentUserId;

            var content = await _myAppDB.Contents
                .Where(c => c.Id == contentId).Include(t => t.Types)
                .Select(c => new DtoGetFullContent
                {
                    // خريطة المحتوى (افترض أن الدالة تقبل الـ entity وتعيد DTO)
                    Content = MappingData.MapTheDataContent(c),

                    // حوّل النتائج إلى قوائم مادية
                    Files = c.Files.Select(f => MappingData.MapThtDataFile(f)).ToList(),

                    Resources = c.Resource.Select(r => MappingData.MapThtDataResource(r)).ToList(),

                    Category = c.Category != null ? MappingData.MapTheCategory(c.Category) : null,

                    Tags = c.ContentTags
                             .Select(ct => ct.Tag != null ? ct.Tag.keyWord : null)
                             .Where(t => t != null)
                             .ToList(),

                    // نميز عدد الاعجابات الإيجابية والسالبـة بناءً على TypeLike (افتراضك السابق)
                    InteractiveCounts = new DtoGetInteractiveCount
                    {
                        CommentCount = c.Comments.Count(), // عدد التعليقات
                        LikeCount = c.Likes.Count(l => l.TypeLike == true), // الاعجابات الحقيقية
                        NotLikeCount = c.Likes.Count(l => l.TypeLike == false), // عدم الاعجاب
                        ShowCount = c.Showings.Count()
                    },

                    MyInterActive = new DtoGetMyInteractiveToContent
                    {
                        // شوف اذا userId موجود ثم نتحقق من وجود تفاعل لهذا المستخدم
                        IsLike = userId != null && c.Likes.Any(l => l.UserId == userId && l.TypeLike == true),
                        IsNotLike = userId != null && c.Likes.Any(l => l.UserId == userId && l.TypeLike == false),
                        IsLove = userId != null && c.Loves.Any(l => l.UserId == userId),

                    }
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return content;
        }


        public async Task<Dictionary<string, DtoGetMyInteractiveToContent>> GetUserInteractionsForContentIds( string userId, List<string> contentIds)
        {
            var result = contentIds
                .Distinct()
                .ToDictionary(id => id, id => new DtoGetMyInteractiveToContent());

            if (string.IsNullOrEmpty(userId) || result.Count == 0)
                return result;

            var guids = contentIds.Select(Guid.Parse).ToList();

            var likes = await _myAppDB.Likes
                .Where(l => l.UserId == userId && guids.Contains(l.ContentId))
                .Select(l => new { l.ContentId, l.TypeLike })
                .ToListAsync();

            var loves = await _myAppDB.Loves
                .Where(x => x.UserId == userId && guids.Contains(x.ContentId))
                .Select(x => x.ContentId)
                .ToListAsync();

            foreach (var l in likes)
            {
                var key = l.ContentId.ToString();
                if (l.TypeLike)
                    result[key].IsLike = true;
                else
                    result[key].IsNotLike = true;
            }

            foreach (var cid in loves)
            {
                var key = cid.ToString();
                result[key].IsLove = true;
            }

            return result;
        }


        public async Task<IEnumerable<CachedContentDto>> GetCachedContentsAsync(DtoModelBrowsing model)
        {
            var query = BuildBaseQuery(model)
                .AsNoTracking();

            query = ApplySorting(query, model.Sort);

            var contentList = await query
                .Skip(model.Skip)
                .Take(model.Take)
                .ToListAsync();

            if (contentList.Count == 0)
                return Enumerable.Empty<CachedContentDto>();

            var contentIds = contentList.Select(c => c.Id).ToList();

            // تم إلغاء Task.WhenAll والاكتفاء بالتنفيذ المتسلسل
            var showCounts = await _myAppDB.showings
                .Where(s => contentIds.Contains(s.ContentId))
                .GroupBy(s => s.ContentId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            var likeCounts = await _myAppDB.Likes
                .Where(l => contentIds.Contains(l.ContentId) && l.TypeLike)
                .GroupBy(l => l.ContentId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            var notLikeCounts = await _myAppDB.Likes
                .Where(l => contentIds.Contains(l.ContentId) && !l.TypeLike)
                .GroupBy(l => l.ContentId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            var commentCounts = await _myAppDB.Comments
                .Where(c => contentIds.Contains(c.ContentId))
                .GroupBy(c => c.ContentId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            var loveCounts = await _myAppDB.Loves
                .Where(l => contentIds.Contains(l.ContentId))
                .GroupBy(l => l.ContentId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            var userIds = contentList
                .Select(c => c.UserId)
                .Where(u => !string.IsNullOrEmpty(u))
                .Distinct()
                .ToList();

            var users = await GetUserDetailsAsync(userIds);

            var result = contentList.Select(content =>
            {
                var cid = content.Id;

                var interactiveCounts = new DtoGetInteractiveCount
                {
                    ShowCount = showCounts.GetValueOrDefault(cid, 0),
                    LikeCount = likeCounts.GetValueOrDefault(cid, 0),
                    NotLikeCount = notLikeCounts.GetValueOrDefault(cid, 0),
                    CommentCount = commentCounts.GetValueOrDefault(cid, 0),
                 
                };

                users.TryGetValue(content.UserId, out var author);

                return new CachedContentDto
                {
                    ContentId = cid.ToString(),
                    Content = content.MapTheDataShortContent(),
                    InteractiveCounts = interactiveCounts,
                    ShortDetailsUser = author,
                    Category = MappingData.MapTheCategory(content.Category)
                };
            });

            return result;
        }

        public async Task<IEnumerable<DtoGetDataContentBrowsing>> GetSuggestedContentsAsync(DtoModelSuggestedContent model)
        {
            
            var baseContent = await GetBaseContentAsync(Guid.Parse(model.ContentId));

            if (baseContent == null)
                return Enumerable.Empty<DtoGetDataContentBrowsing>();

            
            var query = BuildSuggestionQueryWithScore(baseContent);

            var contents = await query
                .Skip(model.Spik)
                .Take(model.Take)
                .AsNoTracking() 
                .ToListAsync();

            var userIds = contents.Select(c => c.UserId).Distinct().ToList();

            var users = await GetUserDetailsAsync(userIds);

            var result = contents
                .Select(c => ProjectToDto(c, users, model.CurrentUserId))
                .ToList();

            return result;
        }

        public async Task<IEnumerable<DtoGetContent>> GetDataBrowsingByAdmin(DtoModelBrowsingByAdmin model)
        {
            var query = BuildBaseQueryBrowsing(model.UserId, model.CategoryId, model.Type, model.SearchKey,model.IsActive);

            query = query
              .Include(c => c.Category)
              .Include(c => c.Types).OrderByDescending(c => c.DateCreate);

             query =  query
               .Skip(model.Skip * model.Take)
               .Take(model.Take);
               
            return await query.Select(c => c.MapTheDataContent()).ToListAsync();

        }
    
        private IQueryable<Content> BuildBaseQuery(DtoModelBrowsing model)
        {

            var query = BuildBaseQueryBrowsing(model.UserName, model.CategoryId, model.Type, model.SearchKey);

            // Include المرتبطة الضرورية فقط
            query = query
                .Include(c => c.Category)
                .Include(c => c.Types);
              

            return query;

        }

        private IQueryable<Content> BuildBaseQueryBrowsing(string? userId, string? categoryId, string? type, string? searchKey = null, bool? isActive = true)
        {

            var query = _myAppDB.Contents.AsQueryable();

            if (!string.IsNullOrEmpty(type) && Guid.TryParse(type, out var typeId))
            {
                query = query.Where(c => c.TypeId == typeId);
            }

            if (!string.IsNullOrEmpty(categoryId) && Guid.TryParse(categoryId, out var categoryIdG))
            {
                query = query.Where(c => c.CategoryId == categoryIdG);
            }

            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(c => c.UserId == userId);
            }

            if (isActive != null)
            {
                query = query.Where(c => c.IsActive == isActive);
            }

            if (!string.IsNullOrEmpty(searchKey))
            {
                string search = $"%{searchKey}%"; // يضيف % للبحث الجزئي

                query = query.Where(c =>
                    EF.Functions.Like(c.Title, search) ||
                    EF.Functions.Like(c.SecondaryTitle, search) ||
                    c.ContentTags.Any(ct => EF.Functions.Like(ct.Tag.keyWord, search))
                );
            }
            return query;

        }

        private IQueryable<Content> ApplySorting(IQueryable<Content> query, string? sort)
        {
            if (string.IsNullOrEmpty(sort) || !Enum.TryParse<SortData.SortType>(sort, out var sortType))
                sortType = SortData.SortType.Newest;

            switch (sortType)
            {
                case SortData.SortType.Newest:
                    query = query.OrderByDescending(c => c.DateCreate);
                    break;
                case SortData.SortType.MostViewed:
                    query = query.OrderByDescending(c => c.Showings.Count);
                    break;
                case SortData.SortType.MostLiked:
                    query = query.OrderByDescending(c => c.Likes.Count);
                    break;
                case SortData.SortType.MostCommentd:
                    query = query.OrderByDescending(c => c.Comments.Count);
                    break;
                case SortData.SortType.MostLoved:
                    query = query.OrderByDescending(c => c.Loves.Count);
                    break;
                default:
                    query = query.OrderByDescending(c => c.DateCreate);
                    break;
            }

            return query;
        }


        private async Task<Dictionary<string, DtoGetShortDetailsUser>> GetUserDetailsAsync(List<string> userIds)
        {
            var users = await _userManager.Users
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new DtoGetShortDetailsUser
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    UrlImage = u.UrlImage,
                    Details = u.Details,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                })
                .ToListAsync();

            return users.ToDictionary(u => u.Id, u => u);
        }


        private DtoGetDataContentBrowsing ProjectToDto(Content content, Dictionary<string, DtoGetShortDetailsUser> users, string? myUserId)
        {
            var interactiveCounts = new DtoGetInteractiveCount
            {
                ShowCount = content.Showings?.Count ?? 0,
                LikeCount = content.Likes?.Count(l => l.TypeLike) ?? 0,
                CommentCount = content.Comments?.Count ?? 0,
                NotLikeCount = content.Likes?.Count(l => !l.TypeLike) ?? 0
            };

            var myInterActive = new DtoGetMyInteractiveToContent();
            if (!string.IsNullOrEmpty(myUserId))
            {
                myInterActive.IsLike = content.Likes?.Any(l => l.UserId == myUserId && l.TypeLike) ?? false;
                myInterActive.IsNotLike = content.Likes?.Any(l => l.UserId == myUserId && !l.TypeLike) ?? false;
                myInterActive.IsLove = content.Loves?.Any(l => l.UserId == myUserId) ?? false;
            }


            users.TryGetValue(content.UserId, out var authorDetails);

            return new DtoGetDataContentBrowsing
            {
                Content = MappingData.MapTheDataShortContent(content),
                InteractiveCounts = interactiveCounts,
                MyInterActive = myInterActive,
                ShortDetailsUser = authorDetails,
                Category = MappingData.MapTheCategory(content.Category),
            };
        }

        private async Task<Content?> GetBaseContentAsync(Guid contentId)
        {
            return await _myAppDB.Contents.AsNoTracking().Include(c => c.ContentTags)
                    .ThenInclude(ct => ct.Tag)
                .FirstOrDefaultAsync(c => c.Id == contentId);
        }

      
        private IQueryable<Content> BuildSuggestionQuery(Content baseContent)
        {
         
            var tagIds = baseContent.ContentTags.Select(ct => ct.TagId).ToList();

          
            var query = _myAppDB.Contents
                .Include(c => c.Category)
                .Include(c => c.Types)
                .Include(c => c.Likes)
                .Include(c => c.Comments)
                .Include(c => c.Loves)
                .Include(c => c.Showings)
                .Include(c => c.ContentTags)
                    .ThenInclude(ct => ct.Tag)
                .Where(c => c.Id != baseContent.Id)
       
                .Where(c =>
                    (baseContent.CategoryId != null && c.CategoryId == baseContent.CategoryId) ||
                    (baseContent.TypeId != null && c.TypeId == baseContent.TypeId) ||
                    c.ContentTags.Any(ct => tagIds.Contains(ct.TagId))
                )
             
                .OrderByDescending(c => c.DateCreate);

            return query;
        }

    
        private IQueryable<Content> BuildSuggestionQueryWithScore(Content baseContent)
        {
            // 1) جهّز قائمة الوسوم للمحتوى الأساسي حتى نقارن عليها
            var tagIds = baseContent.ContentTags.Select(ct => ct.TagId).ToList();

            // 2) نبني استعلام المحتويات مع كل الـ Include اللازمة (مثل السابق)
            var query = _myAppDB.Contents
                .Include(c => c.Category)
                .Include(c => c.Types)
                .Include(c => c.Likes)
                .Include(c => c.Comments)
                .Include(c => c.Loves)
                .Include(c => c.Showings)
                .Include(c => c.ContentTags)
                    .ThenInclude(ct => ct.Tag)
                .Where(c => c.Id != baseContent.Id) // استبعاد نفس المحتوى
                .Select(c => new
                {
                    Content = c,

                    // 3) نحسب درجة التشابه (Score):
                    Score =
                        // تطابق التصنيف يعطي +2
                        (c.CategoryId == baseContent.CategoryId ? 2 : 0) +

                        // تطابق النوع يعطي +1
                        (c.TypeId == baseContent.TypeId ? 1 : 0) +

                        // لكل Tag مشترك نعطي +3 (نحسب عدد الوسوم المتقاطعة * 3)
                        (c.ContentTags.Count(ct => tagIds.Contains(ct.TagId)) * 3)
                })
                // 4) نرتب حسب الـ Score أولًا (الأعلى أفضل)، ولو تعادلوا نرتب بالأحدث
                .OrderByDescending(x => x.Score)
                .ThenByDescending(x => x.Content.DateCreate)
                .Select(x => x.Content);

            return query;
        }

        
    }
}
