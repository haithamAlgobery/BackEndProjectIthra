using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoEmail
{
    public class GetEmailDto
    {
        public string UserId { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public bool IsAttachments { get; set; }
        public DateTime DateSend { get; set; }
    }
}
