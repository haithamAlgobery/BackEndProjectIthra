using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoCategory
{
    public class DtoCategoryTree
    {
        public DtoGetCategory MeCategory { get; set; }
        public List<DtoCategoryTree> Children { get; set; }
    }
}
