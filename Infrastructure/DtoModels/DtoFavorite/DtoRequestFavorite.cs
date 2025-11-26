using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoFavorite
{
    public class DtoRequestFavorite
    {
     
        public string ContentId { get; set; }

        [JsonIgnore]
        public string? UserId { get; set; }

    }
}
