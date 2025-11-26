using Domain.Models;
using Infrastructure.Data;
using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.FolderRepository.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryResource :IRepository<Resource>
    {
        Task<IEnumerable<DtoGetResource>> GetResourceByIdContent(Guid ContentId);
        Task<Resource> GetResourceByIdWithContent(Guid id);

   
    }
}
