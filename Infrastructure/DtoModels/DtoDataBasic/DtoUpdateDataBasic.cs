using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoDataBasic
{
    public class DtoUpdateDataBasic
    {
        public string Title { get; set; }
        
        public string Description { get; set; }
        public IFormFile? FileImage { get; set; }
        public IFormFile? FileLogo { get; set; }
      
        public string NameWeb { get; set; }

        [JsonIgnore]
        public string? PathRoot { get; set; }

    }
}
