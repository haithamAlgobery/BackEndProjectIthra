using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoUser
{
    public class DtoUpdateDataUser
    {


  
        public string? LastName { get; set; }
   
        public string FirstName { get; set; }
    
        public string PhoneNumber { get; set; }
   
        public string Details { get; set; }


        [JsonIgnore]
        public string? UserId { get; set; }
    }
}
