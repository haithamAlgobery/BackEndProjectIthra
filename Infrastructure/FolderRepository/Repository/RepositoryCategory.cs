using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class RepositoryCategory : Repository<Categories>,IRepositoryCategory
    {
        public RepositoryCategory(MyAppDBContext myAppDB):base(myAppDB)
        {
            _myAppDB = myAppDB;
        }

        public MyAppDBContext _myAppDB { get; }

       

        public async Task<IEnumerable<DtoGetCategory>> GetAllCategoriesDtoAsync()
        {
            return await _myAppDB.Categories.Select(c => new DtoGetCategory {
                Id=c.Id.ToString(),
                Title=c.Title ,
                Description=c.Description,
                DateCreated=c.DateCreated,
                CategoryMainId=c.CategoryId.ToString(),
                UrlImage=c.UrlImage,
                Icon=c.Icon,
                UserCreated=c.UserId,
            
            }).ToListAsync();
        }

        public async Task<DtoGetCategory> GetCategoryByIdDtoAsync(Guid id)
        {

            return await _myAppDB.Categories.Where(c=>c.Id==id).Select(c => new DtoGetCategory
            {
                Id = c.Id.ToString(),
                Title = c.Title,
                Description = c.Description,
                DateCreated = c.DateCreated,
                CategoryMainId = c.CategoryId.ToString(),
                UrlImage = c.UrlImage,
                Icon = c.Icon,
                UserCreated = c.UserId,

            }).FirstAsync();
        }

        public async Task<bool> HasCircularReference(Guid categoryId, Guid newParentId)
        {
            while (true)
            {
                if (categoryId == newParentId)
                    return true;

                var parent = await _context.Categories
                    .Where(c => c.Id == newParentId)
                    .Select(c => c.CategoryId)
                    .FirstOrDefaultAsync();

                if (parent == null)
                    return false;

                newParentId = parent.Value;
            }
        }

        public async Task<bool> DeletedByConvartChildrenToNull(Guid CategoryId)
        {
            var category = await _context.Categories
      .Include(c => c.Children)
      .FirstOrDefaultAsync(c => c.Id == CategoryId);


            foreach (var child in category.Children)
            {
                child.CategoryId = null;

            }
            _context.Categories.Remove(category);

            return true;
        }


        public async Task<IEnumerable<DtoGetCategory>> GetMainCategories()
        {
            return await _myAppDB.Categories.Where(c => c.CategoryId == null).Select(c => new DtoGetCategory
            {
                Id = c.Id.ToString(),
                Title = c.Title,
                Description = c.Description,
                DateCreated = c.DateCreated,
                CategoryMainId = c.CategoryId.ToString(),
                UrlImage = c.UrlImage,
                Icon = c.Icon,
                UserCreated = c.UserId,

            }).ToListAsync();
        }

      
        public async Task<IEnumerable<DtoCategoryTree>> GetCategoryHierarchy()
        {
            var allCategories = await _context.Categories.ToListAsync();

            // بناء قاموس لتسهيل الوصول
            var categoryDict = allCategories.ToDictionary(c => c.Id, c => new DtoCategoryTree
            {
                MeCategory = new DtoGetCategory
                {
                    Id = c.Id.ToString(),
                    Title = c.Title,
                    Description = c.Description,
                    DateCreated = c.DateCreated,
                    CategoryMainId = c.CategoryId?.ToString(),
                    UrlImage = c.UrlImage,
                    Icon = c.Icon,
                    UserCreated = c.UserId,
                },
                Children = new List<DtoCategoryTree>()
            });

            // ربط الأقسام الفرعية بالأقسام الرئيسية
            foreach (var category in allCategories)
            {
                if (category.CategoryId != null && categoryDict.ContainsKey(category.CategoryId.Value))
                {
                    categoryDict[category.CategoryId.Value].Children.Add(categoryDict[category.Id]);
                }
            }

            // استخراج الجذور (التي لا يوجد لها CategoryId)
            var roots = categoryDict.Values
                .Where(c => c.MeCategory.CategoryMainId == null)
                .ToList();

            return roots;
        }

        public async Task<IEnumerable<DtoGetCategory>> GetChildrenCategory(Guid categoryId)
        {
           return await _context.Categories.Where(c=>c.CategoryId == categoryId).Select(c => new DtoGetCategory
           {
               Id = c.Id.ToString(),
               Title = c.Title,
               Description = c.Description,
               DateCreated = c.DateCreated,
               CategoryMainId = c.CategoryId.ToString(),
               UrlImage = c.UrlImage,
               Icon = c.Icon,
               UserCreated = c.UserId,

           }).ToListAsync();
        }
    }
}
