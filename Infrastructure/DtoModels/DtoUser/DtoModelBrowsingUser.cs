using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoUser
{
    public class DtoModelBrowsingUser
    {

        [Required]
        public int Take { get; set; }
        [Required]
        public int Spik { get; set; }
        public string? Roles { get; set; }
        public bool? IsActive { get; set; }
        public string? SearchKey { get; set; }
    }
}
