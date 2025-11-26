using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoContent
{
    public class DtoModelSuggestedContent
    {
        
        public string ContentId { get; set; }
    
        public int Take { get; set; }
     
        public int Spik { get; set; }

        [JsonIgnore]
        public string? CurrentUserId { get; set; }
    }
}
