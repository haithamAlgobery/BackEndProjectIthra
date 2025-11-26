using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoUser
{
    public class DtoUpdateImage
    {
        [Required]
        public IFormFile  FileIamge { get; set; }
        [JsonIgnore]
        public string? UserId { get; set; }
        [JsonIgnore]

        public string? RootPath { get; set; }

    }
}
