using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoAuth
{
    public class DtoChangePassword
    {
        public string NewPassword { get; set; }
        public string CurrentPassword { get; set; }
    }
}
