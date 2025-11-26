using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoUser
{
    public class DtoChangePasswordByAdmin
    {
        [Required]
        public string UserId { get; set; }


        [Required]
        public string NewPassword { get; set; }
    }
}
