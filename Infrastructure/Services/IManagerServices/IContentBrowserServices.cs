using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.IManagerServices
{
    public interface IContentBrowserServices
    {
        Task<IResultProcessing<DtoGetFullContent>> GetFullDataContent(string contentId, string userId,bool IsAdmin);

        Task<IResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>> ProcessingDataBrowsing(DtoModelBrowsing model, string userId);
        Task<IResultProcessing<IEnumerable<DtoGetDataContentBrowsing>>> ProcessingGetSuggestedContentsAsync(DtoModelSuggestedContent model);
        Task<IResultProcessing<IEnumerable<DtoGetContent>>> ProcessingDataBrowsingByAdmin(DtoModelBrowsingByAdmin model);
    }

}
