using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoAuth
{
    public class DtoCreateNewUser
    {
     
        public string FirstName { get; set; }
  
        public string? LastName { get; set; }
    
        public string? UserName { get; set; }
       
        public string Email { get; set; }
        public string? Phone { get; set; }
     
        public string Password { get; set; }
      
        public string? Details { get; set; }
        public IFormFile? Image { get; set; }
    }
}
