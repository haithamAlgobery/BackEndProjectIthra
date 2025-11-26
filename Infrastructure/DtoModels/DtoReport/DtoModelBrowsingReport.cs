using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoReport
{
    public class DtoModelBrowsingReport
    {
    
        public int Take { get; set; }
      
        public int Spik { get; set; }
        public bool? IsActive { get; set; }
        public string? SearchKey { get; set; }
        public string? TypeReportId { get; set; }
        public string? ContentId { get; set; }
        public string? UserId { get; set; }
    }
}
