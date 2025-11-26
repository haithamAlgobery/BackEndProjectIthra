using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoTypeContent
{
    public class DtoGetTypeContent
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Code { get; set; }

    }
}
