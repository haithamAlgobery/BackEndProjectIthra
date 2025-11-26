using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Tag:RootModelClass
    {
        public string keyWord { get; set; }
        public ICollection<ContentTag> ContentTags { get; set; }

    }
}
