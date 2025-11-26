using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoContent
{
    public class CachedContentDto
    {
        public string? ContentId { get; set; }
        public GetShortDetailsContentDto? Content { get; set; } // MapTheDataShortContent
        public DtoGetInteractiveCount? InteractiveCounts { get; set; } // aggregated numbers
        public DtoGetShortDetailsUser? ShortDetailsUser { get; set; } // author
        public DtoGetCategory? Category { get; set; }
    }
}
