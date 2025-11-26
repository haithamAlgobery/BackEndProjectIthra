using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoContent
{
    public class DtoCreateNewContent
    {
    
        public string Title { get; set; }
        
        public string Details { get; set; }
        public string? Description { get; set; }
        public IFormFile? FileFromTypeImageOrVido { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public string CategoryId { get; set; }
    
        public string TypeCode { get; set; }


    }
}
