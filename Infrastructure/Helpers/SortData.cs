using Infrastructure.DtoModels.DtoPublic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers
{
    public static class SortData
    {
        public enum SortType 
        { 
            Newest=1,
            MostViewed=2,
            MostLiked=3,
            MostCommentd=4,
            MostLoved=5
        }

        private static readonly Dictionary<string, string> _sortDisplayNames = new Dictionary<string, string>
        {
            {SortType.Newest.ToString(),"الأحدث" },
            {SortType.MostViewed.ToString(),"الأكثر مشاهدة" },
            {SortType.MostLiked.ToString(),"الأكثر اعجاب" },
            {SortType.MostCommentd.ToString(),"الأكثر تعليق" },
            {SortType.MostLoved.ToString(),"الأكثر تفضيل" },
         
        };

        public static List<DtoGetSort> GetSortOptions()
        {
            return _sortDisplayNames.Select(s=> new DtoGetSort { Key=s.Key,Name=s.Value }).ToList();    
        }
        

    }
}
