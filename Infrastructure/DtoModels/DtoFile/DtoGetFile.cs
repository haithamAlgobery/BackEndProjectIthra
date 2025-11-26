using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoFile
{
    public class DtoGetFile
    {
        public string  Id { get; set; }
        public string ContentId { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public DateTime DateCreated { get; set; }
        public double Size { get; set; }
        public string Path { get; set; }
        public string? Type { get; set; }

    }
}
