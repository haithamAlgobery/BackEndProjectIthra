using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoResouce
{
    public class DtoGetResource
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public string ContentId { get; set; }
        public string Details { get; set; }
    }
}
