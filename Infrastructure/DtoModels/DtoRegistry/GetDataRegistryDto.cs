using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoRegistry
{
    public class GetDataRegistryDto
    {
        public string Id { get; set; }
        public string? UserId { get; set; }
        public string? Title { get; set; }
        public string? Details { get; set; }
        public bool IsRead { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
