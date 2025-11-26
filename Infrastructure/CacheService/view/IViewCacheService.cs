using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.CacheService.view
{
    public interface IViewCacheService
    {
        bool TryMarkRecentlyViewed(string userKey, Guid contentId);
    }
}
