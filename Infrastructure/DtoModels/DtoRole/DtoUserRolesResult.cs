using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoRole
{
    public class DtoUserRolesResult
    {
        public string RoleName { get; set; } = string.Empty; 
        public bool HasRole { get; set; } 
    }
}
