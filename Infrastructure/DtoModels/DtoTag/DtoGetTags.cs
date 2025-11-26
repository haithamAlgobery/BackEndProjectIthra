using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoTag
{
    public class DtoGetTags
    {
        public string IdContent { get; set; }
        public List<string> Tags { get; set; }
    }
}
