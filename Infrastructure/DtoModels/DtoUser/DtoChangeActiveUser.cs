using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoUser
{
    public class DtoChangeActiveUser
    {
        [JsonIgnore]
        public string? UserId { get; set; }

        public bool IsActive { get; set; }
    }
}
