using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoGlobalNotifications
{
    public class GlobalNotificationDto
    {
        public string Id { get; set; }
        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
        public DateTime DateCreated { get; set; }
        public int ReplaysCount { get; set; }
    }
}
