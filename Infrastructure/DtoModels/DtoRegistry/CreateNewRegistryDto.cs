using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoRegistry
{
    public class CreateNewRegistryDto
    {
        public string Title { get; set; }
        public string Details { get; set; }
        public string UserId { get; set; }
    }
}
