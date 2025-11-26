using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoReaction
{
    public class DtoOperationsReaction
    {
     
        public string ContentId { get; set; }
        public bool ReactionType { get; set; }
        [JsonIgnore]
        public string? UserId { get; set; }
    }
}
