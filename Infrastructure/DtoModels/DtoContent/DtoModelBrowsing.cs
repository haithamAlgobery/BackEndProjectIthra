using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoContent
{
    public class DtoModelBrowsing
    {
        public string? CategoryId { get; set; }
        public string? Type { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
        public string? Sort { get; set; }
        public string? UserName { get; set; }
        public string? SearchKey { get; set; }
    }
}
