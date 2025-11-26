using Infrastructure.DtoModels.DtoContent;
using Infrastructure.DtoModels.DtoUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoComment
{
    public class DtoGetComment
    {
        public string Id { get; set; }
        public string CommmentText { get; set; }
        public string? UserId { get; set; }
        public DtoGetShortDetailsUser? ShortDetailsUser { get; set; }
        public string ContentId { get; set; }
        public DateTime DateCreated { get; set; }
        public DtoGetContent?  Content { get; set; }
    }
}
