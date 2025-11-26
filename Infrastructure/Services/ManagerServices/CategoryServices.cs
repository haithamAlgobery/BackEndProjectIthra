using Domain.Models;
using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Helpers;
using Infrastructure.ManagmentFiles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.SettingsClass;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.ManagerServices
{
    public class CategoryServices : ICategoryServices
    {
        private readonly IMemoryCache _cache;
        private readonly AppSettings _settings;
        private readonly string NameCache = "GetCategoryHierarchy";
        public CategoryServices(IUnitOfWork unitOf,IManagerFiles managerFiles, IMemoryCache cache,IOptions<AppSettings> options)
        {
            _unitOf = unitOf;
            _cache = cache;
            _managerFiles = managerFiles;
            _settings = options.Value;
        }

        public IUnitOfWork _unitOf { get; }
        public IManagerFiles _managerFiles { get; }

        public async Task<ResultProcessingCategory> CreateNewCategoryAsync(DtoCreatedNewCategory model,string IdUser,string path)
        {
            var result=new ResultProcessingCategory();

            Categories category = new Categories
            {
                Title = model.Title,
                Description = model.Description,
                DateCreated = DateTime.Now,
                Icon=model.Icon,
                UserId = IdUser
                
            };

            string NameFile = string.Empty;

            if (model.Image != null)
            {

                ////upload Image New
                NameFile = DateTime.Now.ToString("yyyyMMddHHmmssff") + model.Image.FileName;
                category.UrlImage = NameFile;


                if (!await _managerFiles.CheckFileIsImage(model.Image))
                {
                    result.Message = "File is not a valid image.";
                    return result;
                }
                   

                if (!await _managerFiles.CheckFileMaxSizeMB(model.Image,_settings.Sizes.SizeImage))
                {
                    result.Message = $"File size exceeds {_settings.Sizes.SizeImage}MB.";
                    return result;
                }
                

            }



            if (! string.IsNullOrEmpty(model.CategoryMainId)) { 
            
                DtoGetCategory categoryMain =await GetCategoryById(model.CategoryMainId);

                if (categoryMain == null) { 
                
                    result.IsSccess=false;
                    result.Message = " Id Category Main Of Error";
                    return result;
                }
                category.CategoryId =Guid.Parse(categoryMain.Id);

            }


             await _unitOf.Category.AddAsync(category);
             _unitOf.Save();


            if (!string.IsNullOrEmpty(NameFile))
            {
                await _managerFiles.UploadFile(NameFile, model.Image!, path);
            }


            result.IsSccess = true;
            result.Message = "Sccess Create New Category";
            _cache.Remove(NameCache);
            result.Category = new DtoGetCategory
            {
                Id=category.Id.ToString(),
                Icon=category.Icon,
                Title=category.Title,
                Description=category.Description,
                UrlImage=category.UrlImage,
                CategoryMainId=category.CategoryId.ToString(),
                DateCreated=category.DateCreated,
            };

            return result;
        }


        public async Task<IEnumerable<DtoGetCategory>> GetAllCategoriesAsync()
        {
            return await _unitOf.Category.GetAllCategoriesDtoAsync();
        }

        public async Task<DtoGetCategory> GetCategoryById(string Id)
        {
            
                if (!Guid.TryParse(Id, out var id))
                {

                    return null;
                }

                try
                {

                    return await _unitOf.Category.GetCategoryByIdDtoAsync(id);
                }
                catch (Exception ex)
                {
                    return null;
                }

            }

        public async Task<bool> DeleteCategoryAsync(string Id,string path)
        {
            var category = await GetCategoryById(Id);

            if(category == null)
                return false;


            if (!string.IsNullOrEmpty(category.UrlImage))
                await _managerFiles.DeleteFile(category.UrlImage, path);

            await _unitOf.Category.DeletedByConvartChildrenToNull(Guid.Parse(category.Id));
            _unitOf.Save();
            _cache.Remove(NameCache);
            return true;

        }



        public async Task<ResultProcessingCategory> UpdateDataCategory(DtoCreatedNewCategory model, string path, string CategoryId)
        {
            var result = new ResultProcessingCategory();

            var category = await _unitOf.Category.GetByIdAsync(Guid.Parse(CategoryId));
            if (category == null)
            {
                result.Message = "Error: Invalid Category ID.";
                return result;
            }

            // تحديث البيانات الأساسية
            category.Title = model.Title;
            category.Description = model.Description;
            category.Icon = model.Icon;

            // التحقق من القسم الرئيسي
            if (!string.IsNullOrEmpty(model.CategoryMainId))
            {
                var parentCategory = await GetCategoryById(model.CategoryMainId);
                if (parentCategory == null)
                {
                    result.IsSccess = false;
                    result.Message = "Error: Parent category not found.";
                    return result;
                }

                if (parentCategory.Id.ToLower() == category.Id.ToString().ToLower())
                {
                    result.IsSccess = false;
                    result.Message = "Error: A category cannot be its own parent.";
                    return result;
                }

                if (await _unitOf.Category.HasCircularReference(category.Id, Guid.Parse(model.CategoryMainId)))
                {
                    result.Message = "Cannot assign the selected parent category because it would create a circular hierarchy.";
                    return result;
                }

                category.CategoryId = Guid.Parse(parentCategory.Id);
            }
            else
            {
                category.CategoryId = null;
            }


            // رفع صورة جديدة إذا وجدت
            if (model.Image != null)
            {
                var imageResult = await ProcessCategoryImage(model.Image, path, category.UrlImage);
                if (imageResult == "File is not a valid image." || imageResult == $"File size exceeds {_settings.Sizes.SizeImage}MB.")
                {
                    result.Message = imageResult;
                    return result;
                }
                category.UrlImage = imageResult;
            }


            await _unitOf.Category.UpdateAsync(category);
            _unitOf.Save();

            result.IsSccess = true;
            result.Message = "Category updated successfully.";
            _cache.Remove(NameCache);
            result.Category = new DtoGetCategory
            {
                Id = category.Id.ToString(),
                Icon = category.Icon,
                Title = category.Title,
                Description = category.Description,
                UrlImage = category.UrlImage,
                CategoryMainId = category.CategoryId?.ToString(),
                DateCreated = category.DateCreated
            };

            return result;
        }


        public async Task<IEnumerable<DtoGetCategory>> GetMainCategories()
        {
            return await _unitOf.Category.GetMainCategories();
        }


        public async Task<IEnumerable<DtoCategoryTree>> GetCategoryHierarchy()
        {
            TimeSpan _threshold = TimeSpan.FromMinutes(_settings.Cache.CacheCategoryByMn);

            if (!_cache.TryGetValue(NameCache, out IEnumerable<DtoCategoryTree>? Data))
            {

                Data =  await _unitOf.Category.GetCategoryHierarchy();
                _cache.Set(NameCache, Data, _threshold);

            }

            return Data!;
        }


        private async Task<string?> ProcessCategoryImage(IFormFile image, string path, string? oldImageUrl)
        {
            if (!await _managerFiles.CheckFileIsImage(image))
                return "File is not a valid image.";

            if (!await _managerFiles.CheckFileMaxSizeMB(image, _settings.Sizes.SizeImage))
                return $"File size exceeds {_settings.Sizes.SizeImage}MB.";

            string fileName = DateTime.Now.ToString("yyyyMMddHHmmssff") + image.FileName;

            await _managerFiles.UploadFile(fileName, image, path);
            if (!string.IsNullOrEmpty(oldImageUrl))
                await _managerFiles.DeleteFile(oldImageUrl, path);

            return fileName;
        }

        public async Task<IEnumerable<DtoGetCategory>> GetChildrenCategory(string categoryId)
        {
                return await _unitOf.Category.GetChildrenCategory(Guid.Parse(categoryId));
        }

    }

}
