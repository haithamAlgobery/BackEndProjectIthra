using Domain.Models;
using Infrastructure.DtoModels.DtoTypeContent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryTypeConetnt : IRepository<Types>
    {
        Task<DtoGetTypeContent> GetTypeContentByCode(string code);
        Task<IEnumerable<DtoGetTypeContent>> GetAllContentTypes();

        Task<bool> DeletedContentTypeByCode(string code);
        public Task<Types> GetTypeContentFull(string code);
    }
}
