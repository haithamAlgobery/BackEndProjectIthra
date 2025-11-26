using Domain.Models;
using Infrastructure.DtoModels.DtoTypeContent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoContent
{
    public class GetShortDetailsContentDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public DateTime DateCreate { get; set; }
        public string UserId { get; set; }
        public string? UrlImage { get; set; }
        public string CategoryId { get; set; }
        public DateTime DateUpdate { get; set; }
        public string Code { get; set; }
    }
}
