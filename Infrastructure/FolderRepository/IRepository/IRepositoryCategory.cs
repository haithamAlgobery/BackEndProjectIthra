using Domain.Models;
using Infrastructure.DtoModels.DtoCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryCategory :IRepository<Categories>
    {
     
        
        public Task<IEnumerable<DtoGetCategory>> GetAllCategoriesDtoAsync();
        public Task<DtoGetCategory> GetCategoryByIdDtoAsync(Guid id);
        public Task<bool> HasCircularReference(Guid categoryId, Guid newParentId);

        public Task<bool> DeletedByConvartChildrenToNull(Guid CategoryId);
        public Task<IEnumerable<DtoGetCategory>> GetMainCategories();

        public  Task<IEnumerable<DtoCategoryTree>> GetCategoryHierarchy();
        public Task<IEnumerable<DtoGetCategory>> GetChildrenCategory(Guid categoryId);
    }
}
