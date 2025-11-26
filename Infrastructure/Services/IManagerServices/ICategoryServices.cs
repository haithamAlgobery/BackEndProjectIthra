using Domain.Models;
using Infrastructure.DtoModels.DtoCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface ICategoryServices
    {
        Task<ResultProcessingCategory> CreateNewCategoryAsync(DtoCreatedNewCategory model,string IdUser,string path);
        Task<IEnumerable<DtoGetCategory>> GetAllCategoriesAsync();
        Task<DtoGetCategory> GetCategoryById(string Id);
        Task<ResultProcessingCategory> UpdateDataCategory(DtoCreatedNewCategory model, string path, string CategoryId);
        Task<bool> DeleteCategoryAsync(string Id,string path);

         Task<IEnumerable<DtoGetCategory>> GetMainCategories();

         Task<IEnumerable<DtoCategoryTree>> GetCategoryHierarchy();

         Task<IEnumerable<DtoGetCategory>> GetChildrenCategory(string categoryId);

    }
}
