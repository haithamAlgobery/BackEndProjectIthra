using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoUser
{
    public class ViewUserDto
    {
        public DtoGetShortDetailsUser? UserData { get; set; }
        public int ContentCount { get; set; }
        public bool IsConnected { get; set; }
    }
}
