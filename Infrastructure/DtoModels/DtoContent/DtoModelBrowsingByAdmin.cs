using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoContent
{
    public class DtoModelBrowsingByAdmin
    {
        public string? CategoryId { get; set; }
        public string? Type { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
        public bool? IsActive { get; set; }
        public string? UserId { get; set; }
        public string? SearchKey { get; set; }

    }
}
