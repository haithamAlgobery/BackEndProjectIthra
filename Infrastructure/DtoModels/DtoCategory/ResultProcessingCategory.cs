using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoCategory
{
    public class ResultProcessingCategory
    {
        public string Message { get; set; }
        public bool IsSccess { get; set; }
        public DtoGetCategory Category { get; set; }
    }
}
