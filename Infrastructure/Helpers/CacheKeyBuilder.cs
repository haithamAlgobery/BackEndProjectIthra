using Infrastructure.DtoModels.DtoContent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers
{
    
       
        public static class CacheKeyBuilder
        {
            // لا تتضمن userId
            public static string Build(DtoModelBrowsing model)
            {
                // canonicalize nulls and sorting strings
                var cat = string.IsNullOrEmpty(model.CategoryId) ? "allcat" : model.CategoryId;
                var type = string.IsNullOrEmpty(model.Type) ? "alltype" : model.Type;
                var sort = string.IsNullOrEmpty(model.Sort) ? "newest" : model.Sort;
                // Note: include Take and Skip (since we cache pages)
                return $"ContentBrowser:cat={cat}:type={type}:sort={sort}:skip={model.Skip}:take={model.Take}";
            }
        }

    
}
