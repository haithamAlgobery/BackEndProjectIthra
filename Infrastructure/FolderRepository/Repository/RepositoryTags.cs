using Domain.Models;
using Infrastructure.Data;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryTags :Repository<Tag>, IRepositoryTags
    {
        public RepositoryTags(MyAppDBContext myAppDB) : base(myAppDB)
    {
        _myAppDB = myAppDB;
    }

    public MyAppDBContext _myAppDB { get; }

        public async Task<bool> AddNewTagsTheContent(List<string> tagNames, Guid IdContent)
        {
            // التأكد من إزالة القيم الفارغة أو المكررة داخل القائمة
            var distinctTags = tagNames
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Select(t => t.Trim().ToLower())
                .Distinct()
                .ToList();

            // البحث عن الوسوم الموجودة بالفعل
            var existingTags = await _context.Tags
                .Where(t => distinctTags.Contains(t.keyWord.ToLower())).ToListAsync();

            // إنشاء الوسوم الجديدة فقط (غير الموجودة)
            var newTagNames = distinctTags
                .Except(existingTags.Select(t => t.keyWord.ToLower()))
                .ToList();

            var newTags = newTagNames.Select(name => new Tag { keyWord = name }).ToList();

            // إضافة الوسوم الجديدة إلى قاعدة البيانات
            _context.Tags.AddRange(newTags);
            await _context.SaveChangesAsync();

            // تجميع جميع الوسوم الحالية والجديدة
            var allTags = existingTags.Concat(newTags).ToList();

            // التأكد من عدم تكرار الربط بين المحتوى والوسوم
            var existingContentTags = await _context.ContentTags
                .Where(ct => ct.ContentId == IdContent)
                .ToListAsync();

            var existingTagIds = existingContentTags.Select(ct => ct.TagId).ToList();

            var newContentTags = allTags
                .Where(tag => !existingTagIds.Contains(tag.Id))
                .Select(tag => new ContentTag
                {
                    ContentId = IdContent,
                    TagId = tag.Id
                }).ToList();

            _context.ContentTags.AddRange(newContentTags);

            await _context.SaveChangesAsync();

            return true;

        }


        public async Task UpdateTagsAsync(List<string> newTagNames, Content content)
        {
            using var transaction = await _myAppDB.Database.BeginTransactionAsync();
            try
            {
                var contentId = content.Id;

                // تمييز الوسوم الجديدة (إزالة التكرارات)
                newTagNames = newTagNames
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Select(name => name.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                // جلب الوسوم القديمة المرتبطة بالمحتوى
                var oldTags = await _myAppDB.ContentTags
                    .Where(tc => tc.ContentId == contentId)
                    .Include(tc => tc.Tag)
                    .ToListAsync();

                var oldTagIds = oldTags.Select(t => t.TagId).ToList();

                // حذف روابط ContentTags القديمة
                _myAppDB.ContentTags.RemoveRange(oldTags);
                await _myAppDB.SaveChangesAsync();

                var existingTags = await _myAppDB.Tags
                    .Where(t => newTagNames.Contains(t.keyWord))
                    .ToListAsync();

                var newTagsToAdd = newTagNames
                    .Except(existingTags.Select(t => t.keyWord), StringComparer.OrdinalIgnoreCase)
                    .Select(name => new Tag { keyWord = name })
                    .ToList();

                if (newTagsToAdd.Any())
                {
                    await _myAppDB.Tags.AddRangeAsync(newTagsToAdd);
                    await _myAppDB.SaveChangesAsync();
                    existingTags.AddRange(newTagsToAdd);
                }

                // إضافة روابط جديدة
                var newContentTags = existingTags.Select(tag => new ContentTag
                {
                    ContentId = contentId,
                    TagId = tag.Id
                }).ToList();

                await _myAppDB.ContentTags.AddRangeAsync(newContentTags);
                await _myAppDB.SaveChangesAsync();

                // حذف الوسوم غير المرتبطة بأي محتوى آخر
                foreach (var oldTag in oldTags)
                {
                    bool isUsed = await _myAppDB.ContentTags
                        .AnyAsync(tc => tc.TagId == oldTag.TagId);

                    if (!isUsed)
                    {
                        _myAppDB.Tags.Remove(oldTag.Tag);
                    }
                }

                await _myAppDB.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("حدث خطأ أثناء تحديث الوسوم: " + ex.Message + (ex.InnerException?.Message ?? ""));
            }
        }

        public async Task<List<string>> GetTagsForContentAsync(Guid contentId)
        {
            // جلب أسماء الوسوم المرتبطة بمحتوى معين
            return await _myAppDB.ContentTags
                .Where(tc => tc.ContentId == contentId)
                .Select(tc => tc.Tag.keyWord)
                .ToListAsync();
        }

        public async Task<bool> DeleteTheTagsByIdContentAndNotDeleteTheTagsContent(Guid contentId)
        {
            // ========== [الخطوة 1] جلب الوسوم القديمة المرتبطة بالمحتوى ==========
            var oldTags = await _myAppDB.ContentTags
                .Where(tc => tc.ContentId == contentId)
                .Include(tc => tc.Tag)
                .ToListAsync();

            if (oldTags == null) 
                return true;


            foreach (var oldTag in oldTags)
            {
                // فحص إذا كانت هذه الوسوم غير مرتبطة بأي محتوى آخر
                bool isUsedElsewhere = await _myAppDB.ContentTags
                    .AnyAsync(tc => tc.TagId == oldTag.TagId && tc.ContentId != contentId);

                if (!isUsedElsewhere)
                {
                    _myAppDB.Tags.Remove(oldTag.Tag);
                }
            }

            await _myAppDB.SaveChangesAsync();


           return true;
        }
    }
}
