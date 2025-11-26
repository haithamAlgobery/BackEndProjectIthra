using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoView
{
    public class RegisterViewsRequest
    {
        public List<string> ContentIds { get; set; } = new();
    }
}
