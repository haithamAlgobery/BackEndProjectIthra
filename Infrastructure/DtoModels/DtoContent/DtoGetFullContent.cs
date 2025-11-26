using Infrastructure.DtoModels.DtoCategory;
using Infrastructure.DtoModels.DtoFile;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoResouce;
using Infrastructure.DtoModels.DtoUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoContent
{
    public class DtoGetFullContent
    {
        public DtoGetContent? Content { get; set; }

        public DtoGetInteractiveCount? InteractiveCounts { get; set; }
        public DtoGetMyInteractiveToContent? MyInterActive { get; set; }

        public DtoGetShortDetailsUser?  ShortDetailsUser { get; set; }

        public DtoGetCategory? Category { get; set; }
        public IEnumerable<DtoGetFile>? Files { get; set; }
        public IEnumerable<DtoGetResource>? Resources { get; set; }
        public List<string>? Tags { get; set; }

    }
}
