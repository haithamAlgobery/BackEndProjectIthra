using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoTypeReport
{
    public class DtoCreateAndUpdateTypeReport
    {
        [JsonIgnore]
        public string? Id { get; set; }
        [Required]
        public string Title { get; set; }
    }
}
