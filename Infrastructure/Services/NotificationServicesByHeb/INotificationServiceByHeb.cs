using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.NotificationServicesByHeb
{
    public interface INotificationServiceByHeb
    {
        Task SendNotificationToAll(string title, string message);
        Task SendNotificationToUserByUserId(string userId, string title, string message);
    }
}
