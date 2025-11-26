using Infrastructure.ConnectionManagmaint;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Hubs
{
    public class NotificationHub : Hub
    {
        private readonly IConnectionManager _connectionManager;
        public NotificationHub(IConnectionManager connectionManager)
        {
            _connectionManager = connectionManager;
            
        }

        public async Task SendNotificationToAll(string title,string message)
        {
            await Clients.All.SendAsync("ReceiveNotification",title, message);
        }
    
        public override async Task OnConnectedAsync()
        {


            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            _connectionManager.AddConnection(Context.ConnectionId, userId);


            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _connectionManager.RemoveConnection(Context.ConnectionId);


            await base.OnDisconnectedAsync(exception);
        }
    }
}
