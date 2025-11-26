using Domain.Models;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IContentBrowserRepository
    {
        Task<DtoGetFullContent> GetFullContentByIdDtoAsync(Guid contentId, string currentUserId);
        Task<IEnumerable<DtoGetDataContentBrowsing>> GetSuggestedContentsAsync(DtoModelSuggestedContent model);
        Task<IEnumerable<DtoGetContent>> GetDataBrowsingByAdmin(DtoModelBrowsingByAdmin model);
        Task<Content?> GetByIdAsync(Guid contentId);
     
        Task<IEnumerable<CachedContentDto>> GetCachedContentsAsync(DtoModelBrowsing model);
        Task<Dictionary<string, DtoGetMyInteractiveToContent>> GetUserInteractionsForContentIds(string userId, List<string> contentIds);

    }
}
