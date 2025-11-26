using Domain.Models;
using Infrastructure.DtoModels.DtoFile;
using Infrastructure.DtoModels.DtoResouce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryFile : IRepository<Files>
    {
        Task<Files> GetFileByIdWithContent(Guid id);
        Task<IEnumerable<DtoGetFile>> GetFilesByIdContent(Guid ContentId);

    }
}
