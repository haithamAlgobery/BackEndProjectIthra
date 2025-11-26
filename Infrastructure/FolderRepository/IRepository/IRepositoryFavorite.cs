using Domain.Models;
using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoFavorite;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.IRepository
{
    public interface IRepositoryFavorite : IRepository<Love>
    {
        Task<Love?> GetFavoriteByContentIdAndUserId(Guid contentId, string userId);
      Task<IEnumerable<DtoGetDataContentBrowsing>> GetDataFavoriteLazy(DtoRequsetGetDataFavorite model, UserManager<ModelUser> _userManager);
    }
}
