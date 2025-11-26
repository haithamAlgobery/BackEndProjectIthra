using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DtoModels.DtoGlobalNotifications
{
    public class CreateAndUpdateGlobalNotificationDto
    {
        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}
