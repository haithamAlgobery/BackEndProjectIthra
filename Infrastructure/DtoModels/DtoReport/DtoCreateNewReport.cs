using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoReport
{
    public class DtoCreateNewReport
    {
    
        public string Title { get; set; }
        public string? Detail { get; set; }
        [JsonIgnore]
        public string? UserId { get; set; }
      
        public string ContentId { get; set; }
        
        public string TypeReportId { get; set; }

    }
}
