using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoFile
{
    public class DtoUpdateFile
    {
        
        public string Id { get; set; }
      
        public IFormFile? file { get; set; }

      
        public string Title { get; set; }
       
        public string Details { get; set; }

    }
}
