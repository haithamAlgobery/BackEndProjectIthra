using Infrastructure.DtoModels.DtoUser;
using Infrastructure.UserFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoCategory
{
    public class DtoGetCategory
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string UrlImage { get; set; }
        public string CategoryMainId { get; set; }
        public DateTime DateCreated { get; set; }
        public string UserCreated { get; set; }
       
    }
}
