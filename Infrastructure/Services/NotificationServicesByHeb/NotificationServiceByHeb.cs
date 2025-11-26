using Infrastructure.ConnectionManagmaint;
using Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.NotificationServicesByHeb
{
    public class NotificationServiceByHeb : INotificationServiceByHeb
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IConnectionManager _connectionManager;

        public NotificationServiceByHeb(IHubContext<NotificationHub> hubContext, IConnectionManager connectionManager)
        {
            _hubContext = hubContext;
            _connectionManager = connectionManager;
        }
        public async Task SendNotificationToAll(string title, string message)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", title,message);
        }

        public async Task SendNotificationToUserByUserId(string userId, string title, string message)
        {
            var connections = _connectionManager.GetConnections(userId);
            if (connections.Any())
            {
                foreach (var connId in connections)
                {
                    await _hubContext.Clients.Client(connId).SendAsync("ReceiveNotification", title, message);
                }
            }
        }
    }
}
