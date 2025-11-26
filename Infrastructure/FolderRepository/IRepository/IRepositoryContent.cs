using Domain.Models;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryContent : IRepository<Content>
    {
        Task<Content> GetContentByIdAsync(Guid Id);
        Task<IEnumerable<DtoGetContent>> GetAllContentDto();
        Task<int> GetContentCountByUserId(string userId);

        Task<List<Guid>> GetExistingContentIdsAsync(IEnumerable<Guid> ids);
        Task<bool> ExistsAsync(Guid id);
        Task<GetSEODto?> GetSEO(Guid id);

    }
}
