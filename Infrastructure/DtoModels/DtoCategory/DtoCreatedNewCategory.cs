using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoCategory
{
    public class DtoCreatedNewCategory
    {
        public string Title  { get; set; }
        public string Description  { get; set; }
        public string? Icon  { get; set; }
        public IFormFile? Image  { get; set; }

        public string? CategoryMainId { get; set; }
    }
}
