using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoContent
{
    public class DtoUpdateContent
    {
        [JsonIgnore]
        public string? IdContent { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public string? Description { get; set; }
        public IFormFile? FileFromTypeImageOrVido { get; set; }
        public string CategoryId { get; set; }

    }
}
