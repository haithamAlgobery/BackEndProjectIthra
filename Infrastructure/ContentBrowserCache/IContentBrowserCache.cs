using Infrastructure.DtoModels.DtoContent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ContentBrowserCache
{
    public interface IContentBrowserCache
    {
        Task<IEnumerable<CachedContentDto>?> GetAsync(DtoModelBrowsing model);
       
        Task SetAsync(DtoModelBrowsing model, IEnumerable<CachedContentDto> data);

        Task RemoveByKey(string key);
    }
}
