using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoFavorite;
using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IFavoriteServices
    {
        Task<IResultProcessing<string>> ProcessingRequstFavorite(DtoRequestFavorite model);
        Task<IResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>> ProcessingGetDataFavoriteLazy(DtoRequsetGetDataFavorite model);
    }
}
