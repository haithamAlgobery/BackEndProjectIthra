using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoView
{
    public class RegisterViewsResult
    {
        public int Requested { get; set; }
        public int InvalidIds { get; set; }
        public int NotFoundContent { get; set; }
        public int DuplicatesSkippedByCache { get; set; }
        public int Inserted { get; set; }
    }
}
